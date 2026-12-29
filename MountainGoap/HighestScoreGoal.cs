// <copyright file="HighestScoreGoal.cs" company="Chris Muller">
// Copyright (c) Chris Muller. All rights reserved.
// </copyright>

namespace MountainGoap {
    using System;
    using System.Collections.Concurrent;

    /// <summary>
    /// Represents a goal to end up in the state with the highest score. Other goals accept the first plan found that meets them. This goal compares all plans it finds within a time limit and uses the best.
    /// It never uses actions that cost <see cref="float.MaxValue"/>, or whose cost callback throws an exception.
    /// </summary>
    public class HighestScoreGoal : BaseGoal {
        /// <summary>
        /// Longest time to spend looking for a better plan.
        /// </summary>
        internal readonly TimeSpan TimeLimit;

        /// <summary>
        /// Callback that scores a state.
        /// </summary>
        private readonly ScoreCallback scoreCallback;

        /// <summary>
        /// Initializes a new instance of the <see cref="HighestScoreGoal"/> class.
        /// </summary>
        /// <param name="scoreCallback">Callback that scores the final state of a plan. Higher is better.
        /// If it throws an exception, the state gets the lowest possible score.</param>
        /// <param name="timeLimit">Longest time to spend looking for a better plan. When it runs out, the best plan found so far is used.</param>
        /// <param name="name">Name of the goal.</param>
        /// <param name="weight">Weight to give the goal.</param>
        public HighestScoreGoal(ScoreCallback scoreCallback, TimeSpan timeLimit, string? name = null, float weight = 1f)
            : base(name, weight) {
            this.scoreCallback = scoreCallback;
            TimeLimit = timeLimit;
        }

        /// <summary>
        /// Gets the score of a state.
        /// </summary>
        /// <param name="state">State to be scored.</param>
        /// <returns>The score of the state.</returns>
        internal float GetScore(ConcurrentDictionary<string, object?> state) {
            try {
                return scoreCallback(state);
            }
            catch {
                return float.NegativeInfinity;
            }
        }
    }
}
