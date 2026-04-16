using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDataStructures.DataStructure.Tree
{
    // Renamed from 'node' to 'TreeNode' to follow PascalCase
    // and to avoid naming conflict with LinkedList.Node
    public class TreeNode
    {
        public Employee Data { get; set; }
        public TreeNode? Left { get; set; }
        public TreeNode? Right { get; set; }


        public TreeNode(Employee Data)
        {
            this.Data = Data;
            Left = Right = null;
        }
    }
}
