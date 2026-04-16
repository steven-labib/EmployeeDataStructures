using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDataStructures.DataStructure.LinkedList
{
    public class Node
    {
        public Employee Data { get; private set; }
        public Node Next { get; set; }
        public Node Previous { get; set; }

        public Node(Employee data)
        {
            Next = Previous = null;
            this.Data = data;
        }

        public void SwapData(Node next)
        {
            (this.Data, next.Data) = (next.Data, this.Data);
        }
    }
}
