using System;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Security.Cryptography.X509Certificates;

namespace EmployeeDataStructures.DataStructure.Tree
{
    /// <summary>
    /// Binary Search Tree implementation for Employee objects.
    /// Organizes employees by ID: left subtree &lt; parent &lt; right subtree.
    /// Supports both recursive and iterative operations.
    /// </summary>
    public class BST
    {
        #region Properties

        public TreeNode Root { get; set; }

        #endregion


        #region Constructor

        public BST()
        {
            Root = null;
        }

        #endregion




        #region Insert (Recursive)

        /// <summary>
        /// Inserts a new Employee into the BST by ID. Duplicates are ignored.
        /// </summary>
        public void Insert(Employee Data)
        {
            Root = InsertNewNode(Root, Data);
        }


        public TreeNode InsertNewNode(TreeNode current, Employee Data)
        {
            // Base case: found empty spot, create new node
            if (current == null)
            {
                return new TreeNode(Data);
            }

            // Recursive case: compare IDs to find correct position
            if (Data.ID > current.Data.ID)
            {
                current.Right = InsertNewNode(current.Right, Data);
            }
            else if (Data.ID < current.Data.ID)
            {
                current.Left = InsertNewNode(current.Left, Data);
            }
            // If IDs are equal -> ignore (no duplicates)

            return current;
        }

        #endregion


        #region Display / Traversal

        /// <summary>
        /// Displays all Employees in ascending order by ID (InOrder traversal).
        /// </summary>
        public void Display()
        {
            InOrder(Root);
        }


        // InOrder: Left -> Root -> Right  (produces sorted output)
        private void InOrder(TreeNode current)
        {
            if (current != null)
            {
                InOrder(current.Left);
                Console.WriteLine(current.Data);
                InOrder(current.Right);
            }
        }

        #endregion


        #region Search

        /// <summary>
        /// Searches for an Employee by ID. Returns the Employee if found, otherwise null.
        /// </summary>
        public Employee? Search(int id)
        {
            var node = FindNode(Root, id);

            if (node == null)
            {
                Console.WriteLine("Not Found");
                return null;
            }
            else
            {
                Console.WriteLine($"Employee Found: {node.Data}");
                return node.Data;
            }
        }


        public TreeNode? FindNode(TreeNode node, int id)
        {
            if (node == null)
                return null;

            if (node.Data.ID == id)
                return node;

            if (id < node.Data.ID)
                return FindNode(node.Left, id);
            else
                return FindNode(node.Right, id);
        }

        #endregion


        #region Delete

        /// <summary>
        /// Deletes an Employee by ID. Handles three cases:
        /// leaf node, one child, or two children (uses InOrder successor).
        /// </summary>
        /// <example>
        /// <code>
        /// // Case 3: Two children - replace with InOrder successor
        /// //     [50] &lt;- Delete          [60]
        /// //     /  \             =>      /  \
        /// //   [30] [70]               [30] [70]
        /// //        /
        /// //      [60] (successor)
        /// </code>
        /// </example>
        public void Delete(int id)
        {
            Root = DeleteNode(Root, id);
        }


        private TreeNode? DeleteNode(TreeNode current, int id)
        {
            if (current == null || id <= 0)
                return current;

            // Search for the node to delete
            if (id < current.Data.ID)
            {
                current.Left = DeleteNode(current.Left, id);
            }
            else if (id > current.Data.ID)
            {
                current.Right = DeleteNode(current.Right, id);
            }
            else
            {
                // Found the node - handle 3 cases

                // Case 1: Leaf node (no children)
                if (current.Left == null && current.Right == null)
                    return null;

                // Case 2a: Only right child exists
                if (current.Left == null)
                    return current.Right;

                // Case 2b: Only left child exists
                if (current.Right == null)
                    return current.Left;

                // Case 3: Two children - use InOrder successor
                var successor = GetSuccessor(current);
                current.Data = successor.Data;
                current.Right = DeleteNode(current.Right, successor.Data.ID);
            }
            return current;
        }


        // InOrder Successor = smallest node in the right subtree
        // (go right once, then keep going left)
        private TreeNode GetSuccessor(TreeNode node)
        {
            var successor = node.Right;

            while (successor != null && successor.Left != null)
            {
                successor = successor.Left;
            }
            return successor;
        }

        #endregion




        #region Insert (Iterative)

        /// <summary>
        /// Inserts a new Employee using iteration instead of recursion.
        /// Safer for very large trees (no stack overflow risk).
        /// </summary>
        public void InsertIterative(Employee Data)
        {
            var newNode = new TreeNode(Data);

            if (Root == null)
            {
                Root = newNode;
                return;
            }

            var current = Root;

            while (true)
            {
                if (Data.ID > current.Data.ID)
                {
                    if (current.Right == null)
                    {
                        current.Right = newNode;
                        return;
                    }
                    current = current.Right;
                }
                else if (Data.ID < current.Data.ID)
                {
                    if (current.Left == null)
                    {
                        current.Left = newNode;
                        return;
                    }
                    current = current.Left;
                }
                else
                {
                    // Duplicate ID - ignore
                    return;
                }
            }
        }

        #endregion


        #region Search (Iterative)

        /// <summary>
        /// Searches for an Employee by ID using iteration.
        /// </summary>
        public Employee? SearchIterative(int id)
        {
            var current = Root;

            while (current != null)
            {
                if (id == current.Data.ID)
                {
                    Console.WriteLine($"Employee Found: {current.Data}");
                    return current.Data;
                }
                else if (id > current.Data.ID)
                {
                    current = current.Right;
                }
                else
                {
                    current = current.Left;
                }
            }

            Console.WriteLine("Not Found");
            return null;
        }

        #endregion


        #region Display / Traversal (Iterative)

        /// <summary>
        /// Displays all Employees in ascending order using a Stack (iterative InOrder).
        /// Avoids the call stack overhead of recursion.
        /// </summary>
        public void DisplayIterative()
        {
            if (Root == null) return;

            var stack = new System.Collections.Generic.Stack<TreeNode>();
            var current = Root;

            while (current != null || stack.Count > 0)
            {
                // 1. Go to leftmost node, push all nodes on the way
                while (current != null)
                {
                    stack.Push(current);
                    current = current.Left;
                }

                // 2. Pop and print
                current = stack.Pop();
                Console.WriteLine(current.Data);

                // 3. Move to right child
                current = current.Right;
            }
        }

        #endregion
    }
}
