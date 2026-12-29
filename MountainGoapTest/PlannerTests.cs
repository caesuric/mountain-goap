namespace MountainGoapTest {
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;

    public class PlannerTests {
        [Fact]
        public void ActionsInADifferentOrderAreTheSameSituation() {
            var costChecks = 0;
            var switches = Enumerable.Range(0, 10).Select(i => $"switch{i}").ToList();
            var agent = CreateAgent(
                new Goal(desiredState: switches.ToDictionary(name => name, name => (object?)true)),
                switches.Select(name => new Action(
                    preconditions: new() { { name, false } },
                    postconditions: new() { { name, true } },
                    costCallback: (action, state) => {
                        costChecks++;
                        return 1f;
                    })));
            foreach (var name in switches) agent.State[name] = false;
            agent.Plan();
            Assert.Equal(10, agent.CurrentActionSequences[0].Count);

            // There are 1,024 ways to set the switches, with at most 10 actions each. There are 3.6 million possible sequences.
            Assert.InRange(costChecks, 1, 10240);
        }

        [Fact]
        public void ListsWithTheSameItemsAreTheSameSituation() {
            var scored = 0;
            var agent = CreateAgent(
                new HighestScoreGoal(
                    state => {
                        scored++;
                        return -((List<string>)state["hand"]!).Count;
                    },
                    System.TimeSpan.FromMinutes(1)),
                new[] { "a", "b", "c", "d" }.Select(card => new Action(
                    stateChecker: (action, state) => ((List<string>)state["hand"]!).Contains(card),
                    stateMutator: (action, state) => state["hand"] = ((List<string>)state["hand"]!).Where(x => x != card).ToList())));
            agent.State["hand"] = new List<string> { "a", "b", "c", "d" };
            agent.Plan();
            Assert.Equal(4, agent.CurrentActionSequences[0].Count);
            Assert.Equal(16, scored);
        }

        /// <summary>
        /// Lists have different hash codes even if only their last items differ, so the planner rarely has to compare
        /// different lists item by item. Those comparisons would make planning very slow.
        /// </summary>
        [Fact]
        public void LongListsAreNotComparedWhenOnlyTheirLastItemsDiffer() {
            var off = new CountingItem();
            var on = new CountingItem();
            var agent = CreateAgent(
                new Goal(desiredState: new() { { "switchedOn", 6 } }),
                Enumerable.Range(94, 6).Select(i => new Action(
                    stateChecker: (action, state) => ReferenceEquals(((List<CountingItem>)state["switches"]!)[i], off),
                    arithmeticPostconditions: new() { { "switchedOn", 1 } },
                    stateMutator: (action, state) => state["switches"] = ((List<CountingItem>)state["switches"]!).Select((item, j) => i == j ? on : item).ToList())));
            agent.State["switchedOn"] = 0;
            agent.State["switches"] = Enumerable.Repeat(off, 100).ToList();
            agent.Plan();
            Assert.Equal(6, agent.CurrentActionSequences[0].Count);
            Assert.Equal(0, off.Comparisons + on.Comparisons);
        }

        /// <summary>
        /// Planning will not throw an exception when the state holds an array with more than one dimension.
        /// </summary>
        [Fact]
        public void TheStateCanHoldAMultiDimensionalArray() {
            var agent = CreateAgent(new Goal(desiredState: new() { { "place", "end" } }), new[] { Move("start", "end", 1f) });
            agent.State["place"] = "start";
            agent.State["grid"] = new int[3, 3];
            agent.Plan();
            Assert.Equal(new[] { "start to end" }, PlanOf(agent));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void EditingAListDuringPlanningDoesNotAffectThePlan(bool useStep) {
            using var listEdited = new ManualResetEventSlim();
            var hand = new List<string> { "sword" };
            var agent = CreateAgent(
                new Goal(desiredState: new() { { "played", "sword" } }),
                new[] {
                    new Action(
                        permutationSelectors: new() {
                            {
                                "card",
                                state => {
                                    listEdited.Wait();
                                    return ((List<string>)state["hand"]!).Cast<object>().ToList();
                                }
                            }
                        },
                        parameterPostconditions: new() { { "card", "played" } })
                });
            agent.State["hand"] = hand;
            if (useStep) agent.Step();
            else agent.PlanAsync();
            hand.Clear();
            listEdited.Set();
            Assert.True(SpinWait.SpinUntil(() => !agent.IsPlanning, 10000));
            Assert.Single(agent.CurrentActionSequences);
        }

        [Fact]
        public void PlanningDoesNotChangeTheListsInTheAgentState() {
            var hand = new List<string>();
            var agent = CreateAgent(
                new Goal(desiredState: new() { { "drawn", true } }),
                new[] {
                    new Action(
                        postconditions: new() { { "drawn", true } },
                        stateMutator: (action, state) => ((List<string>)state["hand"]!).Add("sword"))
                });
            agent.State["hand"] = hand;
            agent.Plan();
            Assert.Single(agent.CurrentActionSequences);
            Assert.Empty(hand);
        }

        [Fact]
        public void GoalsAndPreconditionsMatchListsWithTheSameItems() {
            var agent = CreateAgent(
                new Goal(desiredState: new() { { "team", new List<string> { "Ann", "Bo" } } }),
                new[] {
                    new Action(
                        name: "add Bo",
                        preconditions: new() { { "team", new List<string> { "Ann" } } },
                        postconditions: new() { { "team", new List<string> { "Ann", "Bo" } } })
                });
            agent.State["team"] = new List<string> { "Ann" };
            agent.Plan();
            Assert.Equal(new[] { "add Bo" }, PlanOf(agent));
        }

        [Fact]
        public void ACheaperButLongerPathDoesNotHideOneWithinTheStepLimit() {
            var agent = CreateAgent(
                new Goal(desiredState: new() { { "place", "end" } }),
                new[] { Move("start", "side", 1f), Move("side", "middle", 1f), Move("start", "middle", 5f), Move("middle", "end", 1f) });
            agent.State["place"] = "start";
            agent.StepMaximum = 2;
            agent.Plan();
            Assert.Equal(new[] { "start to middle", "middle to end" }, PlanOf(agent));
        }

        [Fact]
        public void AnActionThatChangesNothingCanStillMeetAComparativeGoal() {
            var agent = CreateAgent(
                new ComparativeGoal(desiredState: new() { { "health", new() { Value = 0, Operator = ComparisonOperator.GreaterThan } } }),
                new[] { new Action(name: "wait") });
            agent.State["health"] = 10;
            agent.Plan();
            Assert.Equal(new[] { "wait" }, PlanOf(agent));
        }

        [Fact]
        public void UsingAnActionTwiceGivesEachStepItsOwnCopy() {
            var agent = CreateAgent(
                new Goal(desiredState: new() { { "steps", 2 } }),
                new[] { new Action(arithmeticPostconditions: new() { { "steps", 1 } }) });
            agent.State["steps"] = 0;
            agent.Plan();
            var plan = agent.CurrentActionSequences[0];
            Assert.Equal(2, plan.Count);
            plan[0].SetParameter("note", "first step only");
            Assert.Null(plan[1].GetParameter("note"));
        }

        [Fact]
        public void PlansCanHaveMoreThan100000Options() {
            var agent = CreateAgent(
                new Goal(desiredState: new() { { "number", 150000 } }),
                new[] {
                    new Action(
                        permutationSelectors: new() { { "number", state => Enumerable.Range(1, 150000).Cast<object>().ToList() } },
                        parameterPostconditions: new() { { "number", "number" } })
                });
            agent.State["number"] = 0;
            agent.Plan();
            Assert.Equal(150000, agent.CurrentActionSequences[0][0].GetParameter("number"));
        }

        private static Agent CreateAgent(BaseGoal goal, IEnumerable<Action> actions) {
            return new Agent(goals: new() { goal }, actions: actions.ToList());
        }

        private static Action Move(string from, string to, float cost) {
            return new Action(name: $"{from} to {to}", cost: cost, preconditions: new() { { "place", from } }, postconditions: new() { { "place", to } });
        }

        private static IEnumerable<string> PlanOf(Agent agent) {
            return agent.CurrentActionSequences.SelectMany(sequence => sequence).Select(action => action.Name);
        }

        /// <summary>
        /// List item that counts how often it is compared with a different item.
        /// </summary>
        private class CountingItem {
            public int Comparisons { get; private set; }

            public override bool Equals(object? obj) {
                Comparisons++;
                return ReferenceEquals(this, obj);
            }

            public override int GetHashCode() {
                return base.GetHashCode();
            }
        }
    }
}
