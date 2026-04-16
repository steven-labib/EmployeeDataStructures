using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDataStructures.DataStructure.Stack
{
    public class EmployeeStack
    {
        private DoubleLinkedList Data { get; set; }

        public EmployeeStack()
        {
            Data = new DoubleLinkedList();
        }


        public bool IsEmpty()
        {
            if (Data.IsEmpty())
                return true;
            return false;
        }




        /*
        Push:
            if stack full
                return
            stack[++top] = data

        Push using LinkedList:
            Data.AddFirst(emp)
        */
        public void Push(Employee emp)
        {
            Data.AddFirst(emp);
        }


        /*
        Pop:
            if stack empty -> return
            top--
        */
        public void Pop()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Stack is Empty");
                return;
            }
            Data.RemoveFirst();
        }



        /*
        Peek:
            check if empty
            return top
        */
        public Employee? Peek()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Stack is Empty");
                return null;
            }

            return Data.GetFirst();
        }




        public void Display()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Stack is Empty");
                return;
            }
            Data.Display();
        }
    }
}
