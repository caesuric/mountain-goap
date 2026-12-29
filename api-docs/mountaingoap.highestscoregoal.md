# HighestScoreGoal

Namespace: MountainGoap

Represents a goal to end up in the state with the highest score. Other goals accept the first plan found that meets them. This goal compares all plans it finds within a time limit and uses the best. It never uses actions that cost float.MaxValue, or whose cost callback throws an exception.

```csharp
public class HighestScoreGoal : BaseGoal
```

Inheritance [Object](https://docs.microsoft.com/en-us/dotnet/api/system.object) → [BaseGoal](./mountaingoap.basegoal.md) → [HighestScoreGoal](./mountaingoap.highestscoregoal.md)

## Fields

### **Name**

Name of the goal.

```csharp
public string Name;
```

## Constructors

### **HighestScoreGoal(ScoreCallback, TimeSpan, String, Single)**

Initializes a new instance of the [HighestScoreGoal](./mountaingoap.highestscoregoal.md) class.

```csharp
public HighestScoreGoal(ScoreCallback scoreCallback, TimeSpan timeLimit, string name, float weight)
```

#### Parameters

`scoreCallback` ScoreCallback<br>
Callback that scores the state a plan ends in. Higher is better. If it throws an exception, the state gets the lowest possible score.

`timeLimit` [TimeSpan](https://docs.microsoft.com/en-us/dotnet/api/system.timespan)<br>
Longest time to spend looking for a better plan. When it runs out, the best plan found so far is used.

`name` [String](https://docs.microsoft.com/en-us/dotnet/api/system.string)<br>
Name of the goal.

`weight` [Single](https://docs.microsoft.com/en-us/dotnet/api/system.single)<br>
Weight to give the goal.
