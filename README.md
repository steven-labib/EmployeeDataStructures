# Employee Data Structures in C#

A comprehensive implementation of fundamental data structures and algorithms in C#, built around a unified `Employee` domain model. Developed as part of the **ITI Full Stack .NET Developer Diploma** program.

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-blue?style=for-the-badge)

---

## 📖 About

This project implements core **Data Structures & Algorithms** from scratch in C#, each working with a shared `Employee` class that implements `IComparable<T>`. The goal is to demonstrate:

- Clean object-oriented design
- Proper use of generics and interfaces
- Both **recursive** and **iterative** implementations
- Performance measurement (time & memory) for each algorithm

---

## 🗂️ Project Structure

```
EmployeeDataStructures/
│
├── 📂 DataStructure/
│   ├── 📂 LinkedList/
│   │   ├── Node.cs                  # Doubly Linked List Node
│   │   ├── DoubleLinkedList.cs      # Doubly Linked List
│   │   └── CircularLinkedList.cs    # Circular Linked List (extends Doubly)
│   │
│   ├── 📂 Stack/
│   │   └── EmployeeStack.cs         # Stack built on top of LinkedList
│   │
│   ├── 📂 Queue/
│   │   └── EmployeeQueue.cs         # Queue built on top of CircularLinkedList
│   │
│   └── 📂 Tree/
│       ├── TreeNode.cs              # BST Node
│       └── BST.cs                   # Binary Search Tree (Recursive + Iterative)
│
├── 📂 Sorting Algorithms/
│   ├── SortArray.cs                 # Sorting algorithms for arrays
│   └── SortLinkedList.cs            # Sorting algorithms for Linked Lists
│
├── 📂 Searching Algorithms/
│   └── Search.cs                    # Binary Search (int[] and Employee[])
│
├── 📂 Helpers/
│   └── PerformanceHelper.cs         # Time & Memory measurement utilities
│
├── 📂 Demos/
│   ├── LinkedListDemo.cs            # LinkedList test scenarios
│   ├── StackDemo.cs                 # Stack test scenarios
│   ├── QueueDemo.cs                 # Queue test scenarios
│   ├── SortingDemo.cs               # Sorting test scenarios
│   ├── SearchDemo.cs                # Binary Search test scenarios
│   └── BSTDemo.cs                   # BST test scenarios
│
├── Employee.cs                      # Shared domain model (implements IComparable)
└── Program.cs                       # Entry point
```

---

## 🔗 Data Structures

### Doubly Linked List

Linear structure where each node holds data plus `Next` and `Previous` pointers.

| Operation          | Time Complexity |
| ------------------ | --------------- |
| `AddFirst()`       | O(1)            |
| `AddLast()`        | O(1)            |
| `AddAfter()`       | O(n)            |
| `RemoveFirst()`    | O(1)            |
| `RemoveLast()`     | O(1)            |
| `Delete(id)`       | O(n)            |
| `Search(id)`       | O(n)            |
| `Count()`          | O(n)            |
| `GetDataByIndex()` | O(n)            |

### Circular Linked List

Extends the Doubly Linked List. The last node points back to the first — forming a cycle.

| Operation        | Time Complexity |
| ---------------- | --------------- |
| `InsertAtLast()` | O(1)            |
| `RemoveFirst()`  | O(1)            |
| `Display()`      | O(n)            |

### Stack (LIFO)

Last-In-First-Out structure implemented on top of Doubly Linked List.

| Operation   | Time Complexity |
| ----------- | --------------- |
| `Push()`    | O(1)            |
| `Pop()`     | O(1)            |
| `Peek()`    | O(1)            |
| `IsEmpty()` | O(1)            |

### Queue (FIFO)

First-In-First-Out structure implemented on top of Circular Linked List.

| Operation   | Time Complexity |
| ----------- | --------------- |
| `Enqueue()` | O(1)            |
| `Dequeue()` | O(1)            |
| `Front()`   | O(1)            |
| `IsEmpty()` | O(1)            |

### Binary Search Tree (BST)

Tree structure where left subtree < parent < right subtree. Includes both **recursive** and **iterative** implementations.

| Operation | Average  | Worst Case |
| --------- | -------- | ---------- |
| `Insert`  | O(log n) | O(n)       |
| `Search`  | O(log n) | O(n)       |
| `Delete`  | O(log n) | O(n)       |
| `Display` | O(n)     | O(n)       |

> **Note:** Worst case (O(n)) occurs when the tree becomes skewed — essentially behaving like a linked list.

**Delete handles 3 cases:**

1. **Leaf node** — simply remove it
2. **One child** — replace with child
3. **Two children** — replace with InOrder successor (smallest in right subtree)

---

## ⚡ Sorting Algorithms

### Array-based sorting

| Algorithm      | Best       | Average    | Worst      | Space    | Stable |
| -------------- | ---------- | ---------- | ---------- | -------- | ------ |
| Selection Sort | O(n²)      | O(n²)      | O(n²)      | O(1)     | ❌     |
| Bubble Sort    | O(n)       | O(n²)      | O(n²)      | O(1)     | ✅     |
| Insertion Sort | O(n)       | O(n²)      | O(n²)      | O(1)     | ✅     |
| Merge Sort     | O(n log n) | O(n log n) | O(n log n) | O(n)     | ✅     |
| Quick Sort     | O(n log n) | O(n log n) | O(n²)      | O(log n) | ❌     |

### LinkedList-based sorting

| Algorithm      | Implementation                        |
| -------------- | ------------------------------------- |
| Bubble Sort    | Swaps data between adjacent nodes     |
| Selection Sort | Finds min node and swaps data         |
| Insertion Sort | Shifts data to maintain sorted prefix |
| Merge Sort     | Uses slow/fast pointer + merge        |
| Quick Sort     | Partitions into less/equal/greater    |

---

## 🔍 Search Algorithms

| Algorithm         | Time Complexity | Requirement   |
| ----------------- | --------------- | ------------- |
| **Binary Search** | O(log n)        | Sorted array  |
| Linear Search     | O(n)            | Any structure |

Binary Search is implemented for both `int[]` and `Employee[]` (by ID).

---

## 📈 Performance Helper

`PerformanceHelper` provides two static methods for benchmarking:

```csharp
// Measure execution time (ms)
PerformanceHelper.MeasureTime(() => {
    SortArray.QuickSort(arr, 0, arr.Length - 1);
});

// Measure memory consumption (KB)
PerformanceHelper.MeasureMemory(() => {
    var list = new DoubleLinkedList();
    // ... operations
});
```

---

## 🚀 Getting Started

### Prerequisites

- **.NET 10 SDK** or higher
- Visual Studio 2022 / VS Code / JetBrains Rider

### Run the project

```bash
# Clone the repository
git clone https://github.com/steven-labib/EmployeeDataStructures.git

# Navigate to the solution directory
cd EmployeeDataStructures

# Build the project
dotnet build

# Run the demos
dotnet run --project EmployeeDataStructures
```

---

## 📝 Usage Examples

### Doubly Linked List

```csharp
var list = new DoubleLinkedList();

list.AddLast(new Employee(25, 5000, "IT", "Ahmed"));
list.AddLast(new Employee(30, 7000, "HR", "Sara"));
list.AddFirst(new Employee(22, 4000, "Finance", "Ali"));

list.Display();
Console.WriteLine($"Count: {list.Count()}");
```

### Stack

```csharp
var stack = new EmployeeStack();

stack.Push(new Employee(25, 5000, "Backend", "Steven"));
stack.Push(new Employee(30, 7000, "Frontend", "George"));

Console.WriteLine($"Top: {stack.Peek()}");
stack.Pop();
```

### Queue

```csharp
var queue = new EmployeeQueue();

queue.Enqueue(new Employee(28, 6000, "Doctor", "Ahmed"));
queue.Enqueue(new Employee(32, 8000, "Pharmacist", "Mona"));

Console.WriteLine($"Front: {queue.Front()}");
queue.Dequeue();
```

### Binary Search Tree

```csharp
var bst = new BST();

bst.Insert(new Employee(25, 5000, "IT", "Ahmed"));
bst.Insert(new Employee(30, 7000, "HR", "Sara"));
bst.Insert(new Employee(22, 4500, "Finance", "Mohamed"));

// InOrder traversal - sorted by ID
bst.Display();

// Iterative search
var found = bst.SearchIterative(25);
```

### Sorting & Performance

```csharp
int[] arr = { 10, 3, 5, 12, 20, 25, 9, 11 };

PerformanceHelper.MeasureTime(() => {
    SortArray.QuickSort(arr, 0, arr.Length - 1);
});
```

---

## 👤 Author

**Steven Ayman**

- GitHub: [@steven-labib](https://github.com/steven-labib)
- LinkedIn: [steven-ayman](https://linkedin.com/in/steven-ayman)

---

## 📄 License

This project is licensed under the MIT License — see the [LICENSE](LICENSE) file for details.

---

⭐ If you found this project useful, give it a star on GitHub!
