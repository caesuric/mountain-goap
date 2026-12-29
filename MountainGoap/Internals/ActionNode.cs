// <copyright file="ActionNode.cs" company="Chris Muller">
// Copyright (c) Chris Muller. All rights reserved.
// </copyright>

namespace MountainGoap {
    using System;
    using System.Collections;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using Priority_Queue;

    /// <summary>
    /// Represents an action node in an action graph.
    /// </summary>
    public class ActionNode : FastPriorityQueueNode {
        /// <summary>
        /// Maximum items in hash code, to keep long lists cheap to hash.
        /// </summary>
        private const int MaximumHashedItems = 16;

        /// <summary>
        /// The node's hash code. Cached from its first use for speed, and so it can't change while the node is a dictionary key.
        /// </summary>
        private int? hashCode;

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionNode"/> class.
        /// </summary>
        /// <param name="action">Action to be assigned to the node.</param>
        /// <param name="state">State to be assigned to the node.</param>
        /// <param name="parameters">Parameters to be passed to the action in the node.</param>
        internal ActionNode(Action? action, ConcurrentDictionary<string, object?> state, Dictionary<string, object?> parameters) {
            Action = action;
            State = state;
            Parameters = parameters;
            Action?.SetParameters(Parameters);
        }

        /// <summary>
        /// Gets or sets the state of the world for this action node.
        /// </summary>
        public ConcurrentDictionary<string, object?> State { get; set; }

        /// <summary>
        /// Gets or sets parameters to be passed to the action.
        /// </summary>
        public Dictionary<string, object?> Parameters { get; set; }

        /// <summary>
        /// Gets or sets the action to be executed when the world is in the defined <see cref="State"/>.
        /// </summary>
        public Action? Action { get; set; }

        /// <summary>
        /// Gets or sets the node from which this node was reached.
        /// </summary>
        internal ActionNode? Previous { get; set; }

        /// <summary>
        /// Gets or sets the total cost of all actions in the plan that lead to this node.
        /// </summary>
        internal float CostFromStart { get; set; }

        /// <summary>
        /// Gets or sets the number of steps leading to this node if the plan has a step limit, otherwise 0.
        /// </summary>
        internal int LimitedSteps { get; set; }

        /// <summary>
        /// Gets or sets the score of this node's state, for a <see cref="HighestScoreGoal"/>.
        /// </summary>
        internal float Score { get; set; }

#pragma warning disable S3875 // "operator==" should not be overloaded on reference types
        /// <summary>
        /// Overrides the equality operator on ActionNodes. Nodes are equal when they represent the same situation, no matter what actions led to it.
        /// </summary>
        /// <param name="node1">First node to be compared.</param>
        /// <param name="node2">Second node to be compared.</param>
        /// <returns>True if equal, otherwise false.</returns>
        public static bool operator ==(ActionNode? node1, ActionNode? node2) {
            if (ReferenceEquals(node1, node2)) return true;
            if (node1 is null || node2 is null) return false;

            // Some goals can only be met after an action, so the starting node never equals a later one.
            if (node1.Action is null != node2.Action is null) return false;
            return node1.LimitedSteps == node2.LimitedSteps && node1.StateMatches(node2);
        }
#pragma warning restore S3875 // "operator==" should not be overloaded on reference types

        /// <summary>
        /// Overrides the inequality operator on ActionNodes.
        /// </summary>
        /// <param name="node1">First node to be compared.</param>
        /// <param name="node2">Second node to be compared.</param>
        /// <returns>True if unequal, otherwise false.</returns>
        public static bool operator !=(ActionNode? node1, ActionNode? node2) {
            return !(node1 == node2);
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) {
            if (obj is not ActionNode item) return false;
            return this == item;
        }

        /// <inheritdoc/>
        public override int GetHashCode() {
            hashCode ??= HashCode.Combine(Action is null, LimitedSteps, GetStateHashCode());
            return hashCode.Value;
        }

        /// <summary>
        /// Cost to traverse this node.
        /// </summary>
        /// <param name="currentState">Current state after previous node is executed.</param>
        /// <returns>The cost of the action to be executed.</returns>
        internal float Cost(ConcurrentDictionary<string, object?> currentState) {
            if (Action == null) return float.MaxValue;
            return Action.GetCost(currentState);
        }

        /// <summary>
        /// Gets a value as a list if it should be compared by its items. Multi-dimensional arrays are not,
        /// because their items cannot be read with a single index.
        /// </summary>
        /// <param name="value">Value to be compared.</param>
        /// <returns>The value as a list, or null if it should be compared as a whole.</returns>
        private static IList? GetComparableList(object? value) {
            return value is Array { Rank: > 1 } ? null : value as IList;
        }

        private static bool ValuesMatch(object? value1, object? value2) {
            if (Equals(value1, value2)) return true;
            if (GetComparableList(value1) is not IList list1 || GetComparableList(value2) is not IList list2) return false;
            if (list1.GetType() != list2.GetType() || list1.Count != list2.Count) return false;
            for (int i = 0; i < list1.Count; i++) if (!ValuesMatch(list1[i], list2[i])) return false;
            return true;
        }

        private static int GetValueHashCode(object? value) {
            if (GetComparableList(value) is not IList list) return value?.GetHashCode() ?? 0;
            var hash = list.Count;
            for (int i = 0; i < list.Count && i < MaximumHashedItems; i++) hash = HashCode.Combine(hash, GetValueHashCode(list[i]));
            return hash;
        }

        private int GetStateHashCode() {
            var hash = 0;
            foreach (var kvp in State) hash ^= HashCode.Combine(kvp.Key, GetValueHashCode(kvp.Value));
            return hash;
        }

        private bool StateMatches(ActionNode otherNode) {
            if (State.Count != otherNode.State.Count) return false;
            foreach (var kvp in State) if (!otherNode.State.TryGetValue(kvp.Key, out var otherValue) || !ValuesMatch(kvp.Value, otherValue)) return false;
            return true;
        }
    }
}