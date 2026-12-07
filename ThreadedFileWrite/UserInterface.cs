/*
 * FILE             : UserInterface.cs
 * PROJECT          : Assignment 7
 * PROGRAMMER       : Joshua Ducharme-Baribeau
 * FIRST VERSION    : December 4 2026
 * DESCRIPTION      : C# Source file for "UserInterface.cs" containing "UserInterface" class.
 *                    The only place where control and output for the program interface should occur.
 *
 *                    
 */
namespace ThreadedFileWrite
{
    /*
     * CLASS        : UserInterface
     * 
     * DESCRIPTION  : UI class has functions used for displaying messages to the screen
     * 
     */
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
