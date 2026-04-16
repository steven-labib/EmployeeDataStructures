using EmployeeDataStructures.DataStructure.Queue;
using System;

namespace EmployeeDataStructures.Demos
{
    public static class QueueDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n========== Queue - Hospital ==========");

            var queue = new EmployeeQueue();

            queue.Enqueue(new Employee(28, 6000, "Surgeon", "Dr. Ahmed"));
            queue.Enqueue(new Employee(32, 8000, "Pharmacist", "Dr. Mona"));
            queue.Enqueue(new Employee(40, 12000, "Cardiologist", "Dr. Hesham"));

            queue.Display();
            Console.WriteLine($"Front: {queue.Front()}");

            queue.Dequeue();
            queue.Display();


            // Built-in Queue<T>
            Console.WriteLine("=== Built-in Queue - Bank ===");

            var builtInQueue = new System.Collections.Generic.Queue<Employee>();

            builtInQueue.Enqueue(new Employee(27, 5500, "Teller", "Mariam"));
            builtInQueue.Enqueue(new Employee(33, 7500, "Loan Officer", "Karim"));
            builtInQueue.Enqueue(new Employee(45, 15000, "Branch Manager", "Sherif"));

            Console.WriteLine($"Front: {builtInQueue.Peek()}");
            builtInQueue.Dequeue();
            Console.WriteLine($"After Dequeue: {builtInQueue.Peek()}");


            // PriorityQueue<TElement, TPriority>
            Console.WriteLine("\n=== PriorityQueue - Emergency Room ===");

            var priorityQueue = new System.Collections.Generic.PriorityQueue<Employee, int>();

            priorityQueue.Enqueue(new Employee(29, 9000, "Nurse", "Salma"), 3);
            priorityQueue.Enqueue(new Employee(38, 14000, "ER Doctor", "Dr. Tarek"), 1); // highest priority
            priorityQueue.Enqueue(new Employee(42, 11000, "Anesthesiologist", "Dr. Nadia"), 2);

            while (priorityQueue.Count > 0)
                Console.WriteLine(priorityQueue.Dequeue());
        }
    }
}
