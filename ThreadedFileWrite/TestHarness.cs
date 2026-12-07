/*
 * FILE             : TestHarness.cs
 * PROJECT          : Assignment 7
 * PROGRAMMER       : Joshua Ducharme-Baribeau
 * FIRST VERSION    : December 4 2026
 * DESCRIPTION      : C# Source file for the test harness
 *                    
 *                    
 *                    
 */

using System.Diagnostics;

namespace ThreadedFileWrite
{

    /*
     * CLASS        : EstablishHarness
     * 
     * DESCRIPTION  : This class is responsible for preparing the test stopwatch, calling the WritingUtilities and results to the display by using the UI class
     * 
     */
    public class TestHarness
    {
        /*
         * METHOD       : EstablishHarness
         * 
         * DESCRIPTION  : a method to prepare the test harrness and results
         * 
         * PARAMETERS   : string[] args: commandline arguments.
         * 
         * RETURNS      : bool
         */
        public void EstablishHarness(string[]? args)
        {
            string filePath = @args[0];
            int targetSize = int.Parse(args[1]);
            int numberOfWriterThreads = int.Parse(args[2]);

            //instantiate the write utilities
            WriteUtilities mainTest = new WriteUtilities();
            
            //start a testing stopwatch
            Stopwatch stopwatch = new Stopwatch();

            UserInterface.Display_message($"\nTest parameters:" +
                $"\nFile Size Requested:\t{targetSize}" +
                $"\nFile location:\t\t{filePath}" +
                $"\nNumber of threads:\t{numberOfWriterThreads}" +
                $"\n\nBeginning test:"
                );

            stopwatch.Start();
            mainTest.StartTest(args);
            stopwatch.Stop();
            UserInterface.Display_message($"\nMain Test Concluded!");
            //display test results
            if (File.Exists(filePath))
            {
                long fileSizeBytes = new FileInfo(filePath).Length;

                UserInterface.Display_message($"\nFile Size requested:\t{args[1]}\nActual Final Size:\t{fileSizeBytes}\nTime Taken:\t\t{stopwatch.Elapsed.Seconds}S : {stopwatch.Elapsed.Milliseconds}mS");
            }
            UserInterface.Display_message("\nExiting...");
            return;
        }

        //other tests could be run from here

       
    }
}
