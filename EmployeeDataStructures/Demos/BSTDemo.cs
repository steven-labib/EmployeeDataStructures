using EmployeeDataStructures.DataStructure.Tree;
using System;

namespace EmployeeDataStructures.Demos
{
    public static class BSTDemo
    {
        public static void RunRecursive()
        {
            Console.WriteLine("\n========== BST Recursive (on Employee) ==========");

            var bst = new BST();

            // 1. Insert employees (IDs are auto-generated)
            Console.WriteLine("--- Inserting Employees ---");
            var emp1 = new Employee(25, 5000, "IT", "Ahmed");
            var emp2 = new Employee(30, 7000, "HR", "Sara");
            var emp3 = new Employee(22, 4500, "Finance", "Mohamed");
            var emp4 = new Employee(28, 6000, "IT", "Fatma");
            var emp5 = new Employee(35, 9000, "Marketing", "Ali");

            bst.Insert(emp1);
            bst.Insert(emp2);
            bst.Insert(emp3);
            bst.Insert(emp4);
            bst.Insert(emp5);

            // 2. Display all (InOrder traversal - sorted by ID)
            Console.WriteLine("\n--- All Employees (Sorted by ID) ---");
            bst.Display();

            // 3. Search using actual IDs
            Console.WriteLine("\n--- Search by ID ---");
            bst.Search(emp3.ID);   // existing
            bst.Search(9999);      // non-existing

            // 4. Test Equals (ID + Name + Department)
            Console.WriteLine("\n--- Test Equals (ID + Name + Dept) ---");
            Employee a = new Employee(40, 8000, "IT", "Khaled");
            Employee b = new Employee(40, 8000, "IT", "Khaled");
            Employee c = new Employee(40, 8000, "HR", "Khaled");  // Different Department

            Console.WriteLine($"a: {a}");
            Console.WriteLine($"b: {b}");
            Console.WriteLine($"c: {c}");

            Console.WriteLine($"\na.Equals(b): {a.Equals(b)}");  // false (different IDs - auto-generated)
            Console.WriteLine($"a.Equals(c): {a.Equals(c)}");  // false (different IDs)

            // 5. Delete by ID (delete the root's right child to trigger two-children case)
            Console.WriteLine("\n--- Delete Employee ---");
            Console.WriteLine($"Deleting ID: {emp2.ID}");
            bst.Delete(emp2.ID);

            Console.WriteLine("\nAfter Delete:");
            bst.Display();
        }



        public static void RunIterative()
        {
            Console.WriteLine("\n========== BST Iterative ==========");

            var bst = new BST();

            // 1. Insert using Iterative
            Console.WriteLine("--- Insert Iterative ---");
            var e1 = new Employee(25, 5000, "IT", "Iterative1");
            var e2 = new Employee(30, 7000, "HR", "Iterative2");
            var e3 = new Employee(22, 4500, "Finance", "Iterative3");
            var e4 = new Employee(28, 6000, "IT", "Iterative4");
            var e5 = new Employee(35, 9000, "Marketing", "Iterative5");

            bst.InsertIterative(e1);
            bst.InsertIterative(e2);
            bst.InsertIterative(e3);
            bst.InsertIterative(e4);
            bst.InsertIterative(e5);

            Console.WriteLine("5 Employees inserted using InsertIterative()");

            // 2. Display Iterative
            Console.WriteLine("\n--- Display Iterative (InOrder with Stack) ---");
            bst.DisplayIterative();

            // 3. Search Iterative (using actual IDs)
            Console.WriteLine("\n--- Search Iterative ---");
            bst.SearchIterative(e3.ID);   // exists
            bst.SearchIterative(9999);    // does not exist

            // 4. Compare Recursive vs Iterative
            Console.WriteLine("\n--- Recursive vs Iterative ---");
            Console.WriteLine("Search Recursive:");
            bst.Search(e1.ID);
            Console.WriteLine("Search Iterative:");
            bst.SearchIterative(e1.ID);
        }
    }
}
