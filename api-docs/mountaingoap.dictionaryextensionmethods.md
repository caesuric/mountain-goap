# DictionaryExtensionMethods

Namespace: MountainGoap

Extension method to copy a dictionary of strings and objects.

```csharp
public static class DictionaryExtensionMethods
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [DictionaryExtensionMethods](./mountaingoap.dictionaryextensionmethods.md)

## Methods

### **Add(ConcurrentDictionary&lt;String, Object&gt;, String, Object)**

Add functionality for ConcurrentDictionary.

```csharp
public static void Add(ConcurrentDictionary<string, object?> dictionary, string key, object? value)
```

#### Parameters

`dictionary` [ConcurrentDictionary&lt;String, Object&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2)<br>
Dictionary to which to add an item.

`key` [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>
Key to add.

`value` [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)?<br>
Value to add.
