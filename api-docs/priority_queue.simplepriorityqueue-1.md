# SimplePriorityQueue&lt;TItem&gt;

Namespace: Priority_Queue

A simplified priority queue implementation. Is stable, auto-resizes, and thread-safe, at the cost of being slightly slower than
 FastPriorityQueue
 This class is kept here for backwards compatibility. It's recommended you use SimplePriorityQueue&lt;TItem, TPriority&gt;

```csharp
public class SimplePriorityQueue<TItem> : SimplePriorityQueue`2, IPriorityQueue`2, IEnumerable`1, System.Collections.IEnumerable
```

#### Type Parameters

`TItem`<br>
The type to enqueue

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → SimplePriorityQueue&lt;TItem, Single&gt; → [SimplePriorityQueue&lt;TItem&gt;](./priority_queue.simplepriorityqueue-1.md)<br>
Implements IPriorityQueue&lt;TItem, Single&gt;, IEnumerable&lt;TItem&gt;, [IEnumerable](https://learn.microsoft.com/en-us/dotnet/api/system.collections.ienumerable)

## Properties

### **Count**

```csharp
public int Count { get; }
```

#### Property Value

[Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

### **First**

```csharp
public TItem First { get; }
```

#### Property Value

TItem<br>

## Constructors

### **SimplePriorityQueue()**

Instantiate a new Priority Queue

```csharp
public SimplePriorityQueue()
```

### **SimplePriorityQueue(IComparer&lt;Single&gt;)**

Instantiate a new Priority Queue

```csharp
public SimplePriorityQueue(IComparer<float> comparer)
```

#### Parameters

`comparer` [IComparer&lt;Single&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.icomparer-1)<br>
The comparer used to compare priority values. Defaults to Comparer&lt;float&gt;.default

### **SimplePriorityQueue(Comparison&lt;Single&gt;)**

Instantiate a new Priority Queue

```csharp
public SimplePriorityQueue(Comparison<float> comparer)
```

#### Parameters

`comparer` [Comparison&lt;Single&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.comparison-1)<br>
The comparison function to use to compare priority values
