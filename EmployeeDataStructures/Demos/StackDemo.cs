using EmployeeDataStructures.DataStructure.Stack;
using System;

namespace EmployeeDataStructures.Demos
{
    public static class StackDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n========== Stack - IT Department ==========");

            var stack = new EmployeeStack();

            stack.Push(new Employee(25, 5000, "Backend Developer", "Steven"));
            stack.Push(new Employee(30, 7000, "Frontend Developer", "George"));
            stack.Push(new Employee(35, 9000, "DevOps Engineer", "Mina"));

            stack.Display();
            Console.WriteLine($"Peek: {stack.Peek()}");

            stack.Pop();
            stack.Display();


            // Using built-in Stack<T> to reverse a string
            Console.WriteLine("=== Reverse String using Built-in Stack ===");

            var built = new System.Collections.Generic.Stack<char>();
            string name = "Ahmed";

            foreach (char c in name)
            {
                built.Push(c);
            }

            while (built.Count > 0)
            {
                var res = built.Pop();
                Console.Write(res);
            }
            Console.WriteLine();
        }
    }
}
