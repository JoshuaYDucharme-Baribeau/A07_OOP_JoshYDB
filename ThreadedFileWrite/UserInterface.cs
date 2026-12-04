using System;
using System.Collections.Generic;
using System.Text;

namespace ThreadedFileWrite
{
    internal class UserInterface
    {
        /*
         * METHOD       : Display_message
         * 
         * DESCRIPTION  : displays a regular message without blocking the program
         * 
         * PARAMETERS   : string message  : [OPTIONAL] A message that will be displayed. 
         *
         * 
         * RETURNS      : NOTHING
         */
        internal static void Display_message(string message = "No message to display.") //default message for debugging
        {
            Console.WriteLine(message);
            return;
        }

        /*
         * METHOD       : Block_program
         * 
         * DESCRIPTION  : displays a message and awaits for key input before continuing
         * 
         * PARAMETERS   : string message_prompt : a string that will be written to the console.
         * 
         * RETURNS      : NOTHING
         */
        internal static void Block_program(string message_prompt = "Press any key to continue...") //sets a default param to make the param optional.
        {
            Console.WriteLine(message_prompt);
            Console.ReadKey();
            return;
        }


    }
}
