using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDataStructures.DataStructure.Queue
{
    public class EmployeeQueue
    {
        private CircularLinkedList Data { get; set; }

        public EmployeeQueue()
        {
            Data = new CircularLinkedList();
        }

        public bool IsEmpty()
        {
            if (Data.IsEmpty())
                return true;
            return false;
        }


        public void Enqueue(Employee emp)
        {
            Data.InsertAtLast(emp);
        }

        public void Dequeue()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Queue is Empty");
                return;
            }
            Data.RemoveFirst();
        }

        public Employee? Front()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Queue is Empty");
                return null;
            }
            return Data.GetFirst();
        }

        public void Display()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Queue is Empty");
                return;
            }
            Data.Display();
        }
    }
}
