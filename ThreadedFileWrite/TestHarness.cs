using System.Diagnostics;

namespace ThreadedFileWrite
{

    /*TO DO LIST
    
    - [DONE] Clean up defunct comments
    - [DONE] fragment and distribute duties to classes (writing utilities class)
    - [DONE] touch up the print statements
    - [DONE] test when running from actual cmd prompt
    - SET standard comments
    */

    public class TestHarness
    {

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
