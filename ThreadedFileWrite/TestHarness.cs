using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using System.IO;




//reminder for Josh: also comment the Run and Program files



namespace ThreadedFileWrite
{

    /*TO DO LIST
    
    - determine required classe/structure
    - main loop
        - random data generator
        - IDEA: get when the file is close to size (margin of 36 chars * num of writing threads) slow down or close certain threads to get accurate measurements
            - note this must be secondary to following requirements, possibly a second version of the harness
    - monitoring thread
        - checks file size 10 times/sec 
        - updates the progress
    - monitor triggers stop condition
    - monitor causes the threads to join
    - 

    */
    //accept arguments




    public class TestHarness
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

        //TimeSpan monitorInterval = TimeSpan.FromMilliseconds(100);

        string filePath;
        int targetSize;
        int numberOfWriterThreads;
        long actualSize;

        public void StartTest(string[] args)
        {

            //capture the validated command line arguments
            filePath = @args[0];
            //  we can skip the try parse since it was already validated
            targetSize = int.Parse(args[1]);
            numberOfWriterThreads = int.Parse(args[2]);

            actualSize = 0;

            UserInterface.Display_message($"\nBeginning test\nTest parameters:" +
                $"\nFile Size Requested:\t{targetSize}" +
                $"\nFile location:\t\t{filePath}" +
                $"\nNumber of threads:\t{numberOfWriterThreads}"
                );

            //create an instance of Random class whose reference will be shared by the threads
            Random dataSeeder = new Random();
            Stopwatch bigBen = new Stopwatch();



            //create a list of writer threads and declare a monitor thread
            Thread[] writerThreads = new Thread[numberOfWriterThreads];
            Thread monitorThread;

            ////assign names to each thread in case they need to be managed
            //for(int i = 0; i < numberOfWriterThreads; i++)
            //{
            //    //need to have a separate int to assign to the names without issue
            //    int threadIndex = i;
            //    writerThreads[i].Name = $"WorkerThread{threadIndex}";
            //}

            //______SINGLE THREAD VERSION PLUS MONITOR_____________

            //Thread t1;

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
            //t1 = new Thread(launchWriter);


            monitorThread.Start(bigBen);
            //start the writers in the list
            for (int i = 0; i < numberOfWriterThreads; i++)
            {
                writerThreads[i].Start(dataSeeder);
            }
            //t1.Start(dataSeeder);





            //_______MAIN THREAD VERSION STRT_________

            //StreamWriter sw = null;
            //char[] data = new char[CHUNKSIZE];
            //sw = new StreamWriter(filePath, true);
            //while(actualSize < targetSize)
            //{
            //    //generate 36 chars
            //    for(int i = 0; i < CHUNKSIZE; i++)
            //    {
            //        data[i] = dataPool[dataSeeder.Next(dataPool.Length)];
            //    }

            //    //write them to the file
            //    lock(lockObject)
            //    {
            //        try
            //        {
            //            sw.Write(data);
            //        }
            //        catch (Exception ex)
            //        {
            //            UserInterface.Display_message($"Error writing to the file: {ex.Message}");
            //        }

            //    }

            //    //theroetical size, needs to be here to progress the loop regardless of success
            //    actualSize += CHUNKSIZE;
            //}
            //if (sw != null)
            //{
            //    sw.Close();
            //}
            //_______MAIN THREAD VERSION ENDS_________




            //wait for the monitorThread to join
            monitorThread.Join();
            //make sure all the threads are joined before main moves on from here
            foreach (Thread writer in writerThreads)
            {
                writer.Join();
            }
            //t1.Join();
            if (sw != null)
            {
                sw.Close();
            }
            if(writerFileStream!=null)
            {
                writerFileStream.Close();
            }

            //display test results
            if (File.Exists(filePath))
            {
                long fileSizeBytes = new FileInfo(filePath).Length;

                UserInterface.Display_message($"\nTest successful\nFile Size requested:\t{targetSize}\nActual Final Size:\t{fileSizeBytes}");
            }

            
            //join the monitor thread
            
            return;
        }


        //private void LaunchWriters()
        //{
        //    ParameterizedThreadStart launchWriter = new ParameterizedThreadStart(Inscribe);
        //}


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

        private void MonitorFileSize(object bigBen)
        {
            int debugCount = 0;
            int debugCount2 = 0;
            //convert object to stopwatch class
            Stopwatch referenceToBigBen = (Stopwatch)bigBen;
            long fileSizeBytes = new FileInfo(filePath).Length;

            //start the stopwatch
            //TimeSpan elapsedFromLastInterval;
            referenceToBigBen.Start();

            FileStream fs = null;

            //monitor has readonly rights to the file but still allows the writer threads to write to the file
            fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

            while (actualSize < targetSize)
            {
                debugCount++;
                if(referenceToBigBen.ElapsedMilliseconds >= 100)
                {
                    debugCount2++;
                    fileSizeBytes = new FileInfo(filePath).Length;
                    referenceToBigBen.Restart();
                    actualSize = fileSizeBytes;
                    UserInterface.Display_message($"File Size: {fileSizeBytes}");
                }
                else
                {
                    Thread.Sleep(1);
                }

            }
            //close the other threads here by changing the volatile bool
            systemsGo = false;

            if(fs != null)
            {
                fs.Close();
            }

            UserInterface.Display_message($"DEBUG TIMES LOOPED: {debugCount} DEBUG TIMES printed??: {debugCount2} File Size: {fileSizeBytes}");
            referenceToBigBen.Stop();
        }
    }
}
