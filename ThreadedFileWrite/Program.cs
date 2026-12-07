/*
 * FILE             : Program.cs
 * PROJECT          : Assignment 7
 * PROGRAMMER       : Joshua Ducharme-Baribeau
 * FIRST VERSION    : December 4 2026
 * DESCRIPTION      : C# Source file with the main entry point
 *                    
 *                    
 *                    
 */

namespace ThreadedFileWrite
{
    /*
     * CLASS        : Program
     * 
     * DESCRIPTION  : Main entry point for the application
     * 
     */
    internal class Program
    {
        /*
            Author's notes: the program is most accurate when using only one thread, and was more accurate to ~36 chars before using threads.
            Additionally, after a certain number of threads (somewhere beyond 3) the benefit of speed for adding threads stagnates but continues to cause the accuracy to drop.
         */

        static void Main(string[] args)
        {
            Run runProgram = new Run();
            runProgram.RunApp(args);
        }
    }
}
