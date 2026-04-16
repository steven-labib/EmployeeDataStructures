using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace EmployeeDataStructures.Helpers
{
    /// <summary>
    /// Helper class to measure memory consumption and execution time of algorithms.
    /// </summary>
    public static class PerformanceHelper
    {
        /// <summary>
        /// Measures the memory used by the given algorithm (in KB).
        /// </summary>
        public static void MeasureMemory(Action algorithm)
        {
            // 1. Clean memory before measuring
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            // 2. Record memory before execution
            long memoryBefore = GC.GetTotalMemory(true);

            // 3. Run the algorithm
            algorithm();

            // 4. Record memory after execution
            long memoryAfter = GC.GetTotalMemory(false);

            // 5. Print in KB
            Console.WriteLine(" ");
            Console.WriteLine($"   Memory Before: {memoryBefore / 1024.0:F2} KB");
            Console.WriteLine($"   Memory After:  {memoryAfter / 1024.0:F2} KB");
            Console.WriteLine($"   Memory Used:   {(memoryAfter - memoryBefore) / 1024.0:F2} KB");
        }


        /// <summary>
        /// Measures the execution time of the given algorithm (in milliseconds).
        /// </summary>
        public static void MeasureTime(Action algorithm)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            // Run the algorithm
            algorithm();

            sw.Stop();

            Console.WriteLine(" ");
            Console.WriteLine($"   Time: {sw.Elapsed.TotalMilliseconds:F4} ms");
        }
    }
}
