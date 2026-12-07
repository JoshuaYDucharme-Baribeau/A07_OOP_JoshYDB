/*
 * FILE             : WriteUtilities.cs
 * PROJECT          : Assignment 7
 * PROGRAMMER       : Joshua Ducharme-Baribeau
 * FIRST VERSION    : December 4 2026
 * DESCRIPTION      : C# Source file for "WriteUtilities.cs".
 * 
 *
 *                    
 */
using System.Diagnostics;

namespace ThreadedFileWrite
{
    /*
     * CLASS        : WriteUtilities
     * 
     * DESCRIPTION  : Contains the writing test and writing utilities for threading
     * 
     */
    internal class WriteUtilities
    {
        //create a lock object
        static readonly object lockObject = new object();

        //create a volatile flag for writers to check when they need to stop
        volatile bool systemsGo = true;

        //use one streamwriter for all the writer threads
        private StreamWriter sw;

        // Delegate needed for callback in code for dispatcher
        const int CHUNKSIZE = 36;
        const string dataPool = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890~@#$%^&*()_+{}[]\\|/\";:<>,.?'-=`";


        string filePath;
        int targetSize;
        int numberOfWriterThreads;
        long actualSize;

        /*
         * METHOD       : StartTest
         * 
         * DESCRIPTION  : a method that creates threads in order to begin the main test and joins them
         * 
         * PARAMETERS   : string[] args: commandline arguments.
         * 
         * RETURNS      : NOTHING
         */
        public void StartTest(string[] args)
        {

            //capture the validated command line arguments
            filePath = @args[0];
            //  we can skip the try parse since it was already validated
            targetSize = int.Parse(args[1]);
            numberOfWriterThreads = int.Parse(args[2]);

            actualSize = 0;

            //create an instance of Random class whose reference will be shared by the threads
            Random dataSeeder = new Random();
            Stopwatch bigBen = new Stopwatch();



            //create a list of writer threads and declare a monitor thread
            Thread[] writerThreads = new Thread[numberOfWriterThreads];
            Thread monitorThread;


            //initialize the streamwriter by creating a write-only filestream
            FileStream writerFileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
            sw = new StreamWriter(writerFileStream);
            //set the streamwriter to flush automatically so that leftover characters from other threads aren't pushed out when the thread switches
            sw.AutoFlush = true;

            ParameterizedThreadStart launchWriter = new ParameterizedThreadStart(Inscribe);
            ParameterizedThreadStart launchMonitor = new ParameterizedThreadStart(MonitorFileSize);

            monitorThread = new Thread(launchMonitor);
            //instantiate the writerThreads from the list
            for (int i = 0; i < numberOfWriterThreads; i++)
            {

                writerThreads[i] = new Thread(launchWriter);
            }



            monitorThread.Start(bigBen);
            //start the writers in the list
            for (int i = 0; i < numberOfWriterThreads; i++)
            {
                writerThreads[i].Start(dataSeeder);
            }


            //wait for the monitorThread to join
            monitorThread.Join();
            //make sure all the threads are joined before main moves on from here
            foreach (Thread writer in writerThreads)
            {
                writer.Join();
            }

            //close streams
            if (sw != null)
            {
                sw.Close();
            }
            if (writerFileStream != null)
            {
                writerFileStream.Close();
            }

            return;
        }

        /*
         * METHOD       : Inscribe
         * 
         * DESCRIPTION  : a method that acts as a paramaterized start's method for writer threads
         * 
         * PARAMETERS   : object dataSeeder: a Random Class.
         * 
         * RETURNS      : NOTHING
         */
        private void Inscribe(object dataSeeder)
        {
            //convert object to random class
            Random referenceToSeeder = (Random)dataSeeder;
            char[] data = new char[CHUNKSIZE];


            while (systemsGo)
            {
                //generate 36 chars
                for (int i = 0; i < CHUNKSIZE; i++)
                {
                    data[i] = dataPool[referenceToSeeder.Next(dataPool.Length)];
                }

                lock (lockObject)
                {
                    //write them to the file
                    try
                    {
                        sw.Write(data);
                    }
                    catch (Exception ex)
                    {
                        UserInterface.Display_message($"Error writing to the file: {ex.Message}");
                    }

                }
            }
        }

        /*
         * METHOD       : MonitorFileSize
         * 
         * DESCRIPTION  : a method that acts as a paramaterized start's method for the monitor thread
         * 
         * PARAMETERS   : object bigBen: a Stopwatch Class object.
         * 
         * RETURNS      : NOTHING
         */
        private void MonitorFileSize(object bigBen)
        {

            //convert object to stopwatch class
            Stopwatch referenceToBigBen = (Stopwatch)bigBen;
            long fileSizeBytes = new FileInfo(filePath).Length;

            //start the stopwatch
            long elapsedTotal = 0;
            referenceToBigBen.Start();

            FileStream fs = null;

            //monitor has readonly rights to the file but still allows the writer threads to write to the file
            fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

            while (actualSize < targetSize)
            {
                if (referenceToBigBen.ElapsedMilliseconds >= 100)
                {
                    fileSizeBytes = new FileInfo(filePath).Length;
                    elapsedTotal += referenceToBigBen.ElapsedMilliseconds;
                    referenceToBigBen.Restart();
                    actualSize = fileSizeBytes;
                    UserInterface.Display_message($"\tFile Size: {fileSizeBytes}\t[elapsed: {elapsedTotal}mS]");
                }
                else
                {
                    Thread.Sleep(1);
                }

            }

            //close the other threads here by changing the volatile bool
            systemsGo = false;

            if (fs != null)
            {
                fs.Close();
            }

            referenceToBigBen.Stop();
        }

    }
}
