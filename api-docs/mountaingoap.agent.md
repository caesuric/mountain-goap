# Agent

Namespace: MountainGoap

GOAP agent.

```csharp
public class Agent
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [Agent](./mountaingoap.agent.md)

## Fields

### **Name**

Name of the agent.

```csharp
public string Name;
```

## Properties

### **CurrentActionSequences**

Gets the chains of actions currently being performed by the agent.

```csharp
public List<List<Action>> CurrentActionSequences { get; }
```

#### Property Value

[List&lt;List&lt;Action&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1)<br>

### **State**

Gets or sets the current world state from the agent perspective.

```csharp
public ConcurrentDictionary<string, object?> State { get; set; }
```

#### Property Value

[ConcurrentDictionary&lt;String, Object&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2)<br>

### **Memory**

Gets or sets the memory storage object for the agent.

```csharp
public Dictionary<string, object?> Memory { get; set; }
```

#### Property Value

[Dictionary&lt;String, Object&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2)<br>

### **Goals**

Gets or sets the list of active goals for the agent.

```csharp
public List<BaseGoal> Goals { get; set; }
```

#### Property Value

[List&lt;BaseGoal&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1)<br>

### **Actions**

Gets or sets the actions available to the agent.

```csharp
public List<Action> Actions { get; set; }
```

#### Property Value

[List&lt;Action&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1)<br>

### **Sensors**

Gets or sets the sensors available to the agent.

```csharp
public List<Sensor> Sensors { get; set; }
```

#### Property Value

[List&lt;Sensor&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1)<br>

### **CostMaximum**

Gets or sets the plan cost maximum for the agent.

```csharp
public float CostMaximum { get; set; }
```

#### Property Value

[Single](https://learn.microsoft.com/en-us/dotnet/api/system.single)<br>

### **StepMaximum**

Gets or sets the step maximum for the agent.

```csharp
public int StepMaximum { get; set; }
```

#### Property Value

[Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

### **IsBusy**

Gets or sets a value indicating whether the agent is currently executing one or more actions.

```csharp
public bool IsBusy { get; set; }
```

#### Property Value

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **IsPlanning**

Gets or sets a value indicating whether the agent is currently planning.

```csharp
public bool IsPlanning { get; set; }
```

#### Property Value

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

## Constructors

### **Agent(String, ConcurrentDictionary&lt;String, Object&gt;, Dictionary&lt;String, Object&gt;, List&lt;BaseGoal&gt;, List&lt;Action&gt;, List&lt;Sensor&gt;, Single, Int32)**

Initializes a new instance of the [Agent](./mountaingoap.agent.md) class.

```csharp
public Agent(string? name = null, ConcurrentDictionary<string, object?>? state = null, Dictionary<string, object?>? memory = null, List<BaseGoal>? goals = null, List<Action>? actions = null, List<Sensor>? sensors = null, float costMaximum = 3.4028235E+38f, int stepMaximum = 2147483647)
```

#### Parameters

`name` [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)?<br>
Name of the agent.

`state` [ConcurrentDictionary&lt;String, Object&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2)?<br>
Initial agent state.

`memory` [Dictionary&lt;String, Object&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2)?<br>
Initial agent memory.

`goals` [List&lt;BaseGoal&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1)?<br>
Initial agent goals.

`actions` [List&lt;Action&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1)?<br>
Actions available to the agent.

`sensors` [List&lt;Sensor&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1)?<br>
Sensors available to the agent.

`costMaximum` [Single](https://learn.microsoft.com/en-us/dotnet/api/system.single)<br>
Maximum cost of an allowable plan.

`stepMaximum` [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>
Maximum steps in an allowable plan.

## Methods

### **Step(StepMode)**

You should call this every time your game state updates.

```csharp
public void Step(StepMode mode = StepMode.Default)
```

#### Parameters

`mode` [StepMode](./mountaingoap.stepmode.md)<br>
Mode to be used for executing the step of work.

### **ClearPlan()**

Clears the current action sequences (also known as plans).

```csharp
public void ClearPlan()
```

### **Plan()**

Makes a plan.

```csharp
public void Plan()
```

### **PlanAsync()**

Makes a plan asynchronously.

```csharp
public void PlanAsync()
```

### **ExecutePlan()**

Executes the current plan.

```csharp
public void ExecutePlan()
```

## Events

### **OnAgentStep**

Event that fires when the agent executes a step of work.

```csharp
public static event AgentStepEvent OnAgentStep;
```

### **OnAgentActionSequenceCompleted**

Event that fires when an action sequence completes.

```csharp
public static event AgentActionSequenceCompletedEvent OnAgentActionSequenceCompleted;
```

### **OnPlanningStarted**

Event that fires when planning begins.

```csharp
public static event PlanningStartedEvent OnPlanningStarted;
```

### **OnPlanningStartedForSingleGoal**

Event that fires when planning for a single goal starts.

```csharp
public static event PlanningStartedForSingleGoalEvent OnPlanningStartedForSingleGoal;
```

### **OnPlanningFinishedForSingleGoal**

Event that fires when planning for a single goal finishes.

```csharp
public static event PlanningFinishedForSingleGoalEvent OnPlanningFinishedForSingleGoal;
```

### **OnPlanningFinished**

Event that fires when planning finishes.

```csharp
public static event PlanningFinishedEvent OnPlanningFinished;
```

### **OnPlanUpdated**

Event that fires when a new plan is finalized for the agent.

```csharp
public static event PlanUpdatedEvent OnPlanUpdated;
```

### **OnEvaluatedActionNode**

Event that fires when the pathfinder evaluates a single node in the action graph.

```csharp
public static event EvaluatedActionNodeEvent OnEvaluatedActionNode;
```
