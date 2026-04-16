using EmployeeDataStructures.DataStructure;
using System;

namespace EmployeeDataStructures.Demos
{
    public static class LinkedListDemo
    {
        public static void RunCustomLinkedList()
        {
            Console.WriteLine("========== Custom Doubly LinkedList ==========");

            var list = new DoubleLinkedList();

            list.AddLast(new Employee(25, 5000, "IT", "Ahmed"));
            list.AddLast(new Employee(30, 7000, "HR", "Sara"));
            list.AddLast(new Employee(35, 9000, "Finance", "Mohamed"));
            list.AddLast(new Employee(28, 6000, "IT", "Fatma"));
            list.Display();

            Console.WriteLine($"Count: {list.Count()}");
            Console.WriteLine($"Search ID:3  => {list.Search(3)}");
            Console.WriteLine($"Search ID:99 => {list.Search(99)}");

            list.AddFirst(new Employee(22, 4000, "HR", "Ali"));
            list.Display();

            list.AddAfter(3, new Employee(27, 5500, "IT", "Nour"));
            list.Display();

            list.Delete(6);
            list.Display();

            list.RemoveFirst();
            list.Display();

            list.RemoveLast();
            list.Display();

            Console.WriteLine($"Index 0  => {list.GetDataByIndex(0)}");
            Console.WriteLine($"Index 1  => {list.GetDataByIndex(1)}");
            Console.WriteLine($"Index 99 => {list.GetDataByIndex(99)}");
        }



        public static void RunBuiltInLinkedList()
        {
            Console.WriteLine("\n========== Built-in .NET LinkedList ==========");

            System.Collections.Generic.LinkedList<Employee> list = new System.Collections.Generic.LinkedList<Employee>();

            list.AddLast(new Employee(22, 8000, "Programming", "Omar"));
            list.AddLast(new Employee(29, 5000, "Marketing", "Youssef"));
            list.AddLast(new Employee(25, 7000, "Video Editing", "Khaled"));

            foreach (var emp in list)
                Console.WriteLine(emp);

            list.AddFirst(new Employee(36, 18000, "Filming", "Hassan"));

            foreach (var emp in list)
                Console.WriteLine(emp);

            Console.WriteLine($"Count: {list.Count}");

            list.RemoveFirst();
            list.RemoveLast();

            foreach (var emp in list)
                Console.WriteLine(emp);
        }



        public static void RunCircularLinkedList()
        {
            Console.WriteLine("\n========== Circular LinkedList ==========");

            var circular = new CircularLinkedList();

            circular.InsertAtLast(new Employee(25, 5000, "Finance", "Amr"));
            circular.InsertAtLast(new Employee(30, 7000, "Entrepreneur", "Tamer"));
            circular.InsertAtLast(new Employee(35, 9000, "Public Relations", "Hana"));
            circular.InsertAtLast(new Employee(28, 6000, "Information Technology", "Layla"));

            circular.Display();
        }
    }
}
