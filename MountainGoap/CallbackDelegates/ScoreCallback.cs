// <copyright file="ScoreCallback.cs" company="Chris Muller">
// Copyright (c) Chris Muller. All rights reserved.
// </copyright>

namespace MountainGoap {
    using System.Collections.Concurrent;

    /// <summary>
    /// Delegate type for a callback that scores the final state of a plan.
    /// </summary>
    /// <param name="state">State as it will be after the plan.</param>
    /// <returns>Score of the state. Higher is better.</returns>
    public delegate float ScoreCallback(ConcurrentDictionary<string, object?> state);
}
