# ActionNode

Namespace: MountainGoap

Represents an action node in an action graph.

```csharp
public class ActionNode : Priority_Queue.FastPriorityQueueNode
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [FastPriorityQueueNode](./priority_queue.fastpriorityqueuenode.md) → [ActionNode](./mountaingoap.actionnode.md)

## Properties

### **State**

Gets or sets the state of the world for this action node.

```csharp
public ConcurrentDictionary<string, object?> State { get; set; }
```

#### Property Value

[ConcurrentDictionary&lt;String, Object&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2)<br>

### **Parameters**

Gets or sets parameters to be passed to the action.

```csharp
public Dictionary<string, object?> Parameters { get; set; }
```

#### Property Value

[Dictionary&lt;String, Object&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2)<br>

### **Action**

Gets or sets the action to be executed when the world is in the defined [ActionNode.State](./mountaingoap.actionnode.md#state).

```csharp
public Action? Action { get; set; }
```

#### Property Value

[Action](./mountaingoap.action.md)<br>

### **Priority**

The Priority to insert this node at.
 Cannot be manually edited - see queue.Enqueue() and queue.UpdatePriority() instead

```csharp
public float Priority { get; protected internal set; }
```

#### Property Value

[Single](https://learn.microsoft.com/en-us/dotnet/api/system.single)<br>

### **QueueIndex**

Represents the current position in the queue

```csharp
public int QueueIndex { get; internal set; }
```

#### Property Value

[Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

## Methods

### **Equals(Object)**

```csharp
public override bool Equals(object? obj)
```

#### Parameters

`obj` [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)?<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **GetHashCode()**

```csharp
public override int GetHashCode()
```

#### Returns

[Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

## Operators

### **operator ==(ActionNode, ActionNode)**

Overrides the equality operator on ActionNodes. Nodes are equal when they represent the same situation, no matter what actions led to it.

```csharp
public static bool operator ==(ActionNode? node1, ActionNode? node2)
```

#### Parameters

`node1` [ActionNode](./mountaingoap.actionnode.md)?<br>
First node to be compared.

`node2` [ActionNode](./mountaingoap.actionnode.md)?<br>
Second node to be compared.

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
True if equal, otherwise false.

### **operator !=(ActionNode, ActionNode)**

Overrides the inequality operator on ActionNodes.

```csharp
public static bool operator !=(ActionNode? node1, ActionNode? node2)
```

#### Parameters

`node1` [ActionNode](./mountaingoap.actionnode.md)?<br>
First node to be compared.

`node2` [ActionNode](./mountaingoap.actionnode.md)?<br>
Second node to be compared.

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
True if unequal, otherwise false.
