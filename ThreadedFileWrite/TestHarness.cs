using System;
using System.Collections.Generic;
using System.Text;






//reminder for Josh: also comment the Run and Program files



namespace ThreadedFileWrite
{

    /*TO DO LIST
    
    - determine required classe/structure
    - accept arguments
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




    internal class TestHarness
    {
        public void StartTest()
        {
            UserInterface.Display_message("\nTest successful");
            return;
        }

    }
}
