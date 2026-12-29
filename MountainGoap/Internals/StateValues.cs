// <copyright file="StateValues.cs" company="Chris Muller">
// Copyright (c) Chris Muller. All rights reserved.
// </copyright>

namespace MountainGoap {
    using System;
    using System.Collections;
    using System.Collections.Concurrent;
    using System.Collections.Generic;

    /// <summary>
    /// Compares and copies the values in a state. Lists and one-dimensional arrays are compared by their items.
    /// Everything else, including a list inside another list, is compared with its own Equals method.
    /// </summary>
    internal static class StateValues {
        /// <summary>
        /// Highest number of  list items to include in a hash code, to keep long lists cheap to hash.
        /// </summary>
        private const int MaximumHashedItems = 16;

        /// <summary>
        /// Copies a state and the lists in it, so that planning is not affected by later changes to the state.
        /// </summary>
        /// <param name="state">State to be copied.</param>
        /// <returns>A copy of the state.</returns>
        internal static ConcurrentDictionary<string, object?> CopyWithLists(ConcurrentDictionary<string, object?> state) {
            var copy = state.Copy();
            foreach (var kvp in state) if (GetComparableList(kvp.Value) is IList list) copy[kvp.Key] = CopyList(list);
            return copy;
        }

        /// <summary>
        /// Indicates whether two values are the same, comparing lists by their items.
        /// </summary>
        /// <param name="value1">First value to be compared.</param>
        /// <param name="value2">Second value to be compared.</param>
        /// <returns>True if the values match, otherwise false.</returns>
        internal static bool Match(object? value1, object? value2) {
            if (Equals(value1, value2)) return true;
            if (GetComparableList(value1) is not IList list1 || GetComparableList(value2) is not IList list2) return false;
            if (list1.GetType() != list2.GetType() || list1.Count != list2.Count) return false;
            for (int i = 0; i < list1.Count; i++) if (!Equals(list1[i], list2[i])) return false;
            return true;
        }

        /// <summary>
        /// Gets a hash code that is the same for all matching values.
        /// </summary>
        /// <param name="value">Value to be hashed.</param>
        /// <returns>The hash code.</returns>
        internal static int GetHashCode(object? value) {
            if (GetComparableList(value) is not IList list) return value?.GetHashCode() ?? 0;
            var hash = list.Count;
            for (int i = 0; i < list.Count && i < MaximumHashedItems; i++) hash = HashCode.Combine(hash, list[i]);
            return hash;
        }

        private static IList? GetComparableList(object? value) {
            if (value is not IList list) return null;
            var type = value.GetType();
            var isList = type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>);
            return isList || type.IsSZArray ? list : null;
        }

        private static object? CopyList(IList list) {
            if (list is Array array) return array.Clone();
            return Activator.CreateInstance(list.GetType(), list);
        }
    }
}
