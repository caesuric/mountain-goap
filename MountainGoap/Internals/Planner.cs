// <copyright file="Planner.cs" company="Chris Muller">
// Copyright (c) Chris Muller. All rights reserved.
// </copyright>

namespace MountainGoap {
    using System.Collections.Concurrent;
    using System.Collections.Generic;

    /// <summary>
    /// Planner for an agent.
    /// </summary>
    internal static class Planner {
        /// <summary>
        /// Makes a plan to achieve the agent's goals.
        /// </summary>
        /// <param name="agent">Agent using the planner.</param>
        /// <param name="state">Copy of the agent's state with which to plan.</param>
        /// <param name="costMaximum">Maximum allowable cost for a plan.</param>
        /// <param name="stepMaximum">Maximum allowable steps for a plan.</param>
        internal static void Plan(Agent agent, ConcurrentDictionary<string, object?> state, float costMaximum, int stepMaximum) {
            Agent.TriggerOnPlanningStarted(agent);
            float bestPlanUtility = 0;
            ActionAStar? astar;
            ActionNode? cursor;
            ActionAStar? bestAstar = null;
            BaseGoal? bestGoal = null;
            foreach (var goal in agent.Goals) {
                Agent.TriggerOnPlanningStartedForSingleGoal(agent, goal);
                ActionGraph graph = new(agent.Actions, state);
                ActionNode start = new(null, state.Copy(), new());
                astar = new(graph, start, goal, costMaximum, stepMaximum);
                cursor = astar.FinalPoint;
                if (cursor is not null && astar.CostSoFar[cursor] == 0) Agent.TriggerOnPlanningFinishedForSingleGoal(agent, goal, 0);
                else if (cursor is not null) Agent.TriggerOnPlanningFinishedForSingleGoal(agent, goal, goal.Weight / astar.CostSoFar[cursor]);
                if (cursor is not null && cursor.Action is not null && astar.CostSoFar.ContainsKey(cursor) && goal.Weight / astar.CostSoFar[cursor] > bestPlanUtility) {
                    bestPlanUtility = goal.Weight / astar.CostSoFar[cursor];
                    bestAstar = astar;
                    bestGoal = goal;
                }
            }
            if (bestPlanUtility > 0 && bestAstar is not null && bestGoal is not null && bestAstar.FinalPoint is not null) {
                UpdateAgentActionList(bestAstar.FinalPoint, agent);
                agent.IsBusy = true;
                Agent.TriggerOnPlanningFinished(agent, bestGoal, bestPlanUtility);
            }
            else Agent.TriggerOnPlanningFinished(agent, null, 0);
            agent.IsPlanning = false;
        }

        /// <summary>
        /// Updates the agent action list with the new plan. Only supports executing one sequence of events at a time for now.
        /// </summary>
        /// <param name="start">Starting node.</param>
        /// <param name="agent">Agent that will implement the plan.</param>
        private static void UpdateAgentActionList(ActionNode start, Agent agent) {
            ActionNode? cursor = start;
            List<Action> actionList = new();
            while (cursor != null && cursor.Action != null) {
                actionList.Add(cursor.Action);
                cursor = cursor.Previous;
            }
            actionList.Reverse();
            agent.CurrentActionSequences.Add(actionList);
            Agent.TriggerOnPlanUpdated(agent, actionList);
        }
    }
}