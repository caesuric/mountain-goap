namespace MountainGoapTest {
    using System.Collections.Generic;
    using System.Linq;

    public class HighestScoreGoalTests {
        [Fact]
        public void ItPicksTheBestPlanInsteadOfTheFirst() {
            var agent = CreateAgent(Move("start", "good", 1f), Move("start", "poor", 1f), Move("poor", "best", 5f));
            agent.Plan();
            Assert.Equal(new[] { "start to poor", "poor to best" }, PlanOf(agent));
        }

        [Fact]
        public void ItStopsWhereTheScoreIsHighest() {
            var agent = CreateAgent(Move("start", "best", 1f), Move("best", "poor", 1f));
            agent.Plan();
            Assert.Equal(new[] { "start to best" }, PlanOf(agent));
        }

        [Fact]
        public void ItDoesNotPlanWhenNothingScoresHigher() {
            var agent = CreateAgent(Move("start", "poor", 1f));
            agent.State["place"] = "good";
            agent.Plan();
            Assert.Empty(agent.CurrentActionSequences);
        }

        [Fact]
        public void ItPicksTheCheapestOfEquallyGoodPlans() {
            var agent = CreateAgent(Move("start", "best", 5f), Move("start", "poor", 1f), Move("poor", "best", 1f));
            agent.Plan();
            Assert.Equal(new[] { "start to poor", "poor to best" }, PlanOf(agent));
        }

        [Fact]
        public void ItSkipsActionsThatCostTheMaximum() {
            var agent = CreateAgent(Move("start", "good", 1f), Move("start", "best", float.MaxValue));
            agent.Plan();
            Assert.Equal(new[] { "start to good" }, PlanOf(agent));
        }

        [Fact]
        public void ItSkipsActionsWhoseCostCallbackThrows() {
            var broken = new Action(
                costCallback: (action, state) => throw new System.InvalidOperationException(),
                postconditions: new() { { "place", "best" } });
            var agent = CreateAgent(Move("start", "good", 1f), broken);
            agent.Plan();
            Assert.Equal(new[] { "start to good" }, PlanOf(agent));
        }

        /// <summary>
        /// The score callback throws an exception for places that have no score.
        /// </summary>
        [Fact]
        public void PlansDoNotEndInAStateWhoseScoreCallbackThrows() {
            var agent = CreateAgent(Move("start", "unknown", 1f), Move("start", "poor", 1f));
            agent.Plan();
            Assert.Equal(new[] { "start to poor" }, PlanOf(agent));
        }

        [Fact]
        public void PlansCanPassThroughAStateWhoseScoreCallbackThrows() {
            var agent = CreateAgent(Move("start", "unknown", 1f), Move("unknown", "best", 1f));
            agent.Plan();
            Assert.Equal(new[] { "start to unknown", "unknown to best" }, PlanOf(agent));
        }

        [Fact]
        public void PlansCanStartInAStateWhoseScoreCallbackThrows() {
            var agent = CreateAgent(Move("unknown", "poor", 1f));
            agent.State["place"] = "unknown";
            agent.Plan();
            Assert.Equal(new[] { "unknown to poor" }, PlanOf(agent));
        }

        [Fact]
        public void ItUsesTheBestPlanSoFarWhenTimeRunsOut() {
            var agent = new Agent(
                state: new() { { "number", 0 } },
                goals: new() { new HighestScoreGoal(state => (int)state["number"]!, System.TimeSpan.FromMilliseconds(100)) },
                actions: new() { new Action(arithmeticPostconditions: new() { { "number", 1 } }) });
            agent.Plan();
            Assert.NotEmpty(agent.CurrentActionSequences);
        }

        private static Agent CreateAgent(params Action[] actions) {
            var scores = new Dictionary<string, float> { { "start", 0f }, { "poor", 1f }, { "good", 2f }, { "best", 3f } };
            return new Agent(
                state: new() { { "place", "start" } },
                goals: new() { new HighestScoreGoal(state => scores[(string)state["place"]!], System.TimeSpan.FromMinutes(1)) },
                actions: actions.ToList());
        }

        private static Action Move(string from, string to, float cost) {
            return new Action(name: $"{from} to {to}", cost: cost, preconditions: new() { { "place", from } }, postconditions: new() { { "place", to } });
        }

        private static IEnumerable<string> PlanOf(Agent agent) {
            return agent.CurrentActionSequences.SelectMany(sequence => sequence).Select(action => action.Name);
        }
    }
}
