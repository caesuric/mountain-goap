# BaseGoal

Namespace: MountainGoap

Represents an abstract class for a goal to be achieved for an agent.

```csharp
public abstract class BaseGoal
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [BaseGoal](./mountaingoap.basegoal.md)

## Fields

### **Name**

Name of the goal.

```csharp
public string Name;
```

## Constructors

### **BaseGoal(String, Single)**

Initializes a new instance of the [BaseGoal](./mountaingoap.basegoal.md) class.

```csharp
protected BaseGoal(string? name = null, float weight = 1f)
```

#### Parameters

`name` [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)?<br>
Name of the goal.

`weight` [Single](https://learn.microsoft.com/en-us/dotnet/api/system.single)<br>
Weight to give the goal.
