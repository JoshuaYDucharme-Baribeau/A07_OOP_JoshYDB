/*
 * FILE             : Run.cs
 * PROJECT          : Assignment 7
 * PROGRAMMER       : Joshua Ducharme-Baribeau
 * FIRST VERSION    : December 4 2026
 * DESCRIPTION      : C# Source file responsible for running the app
 *                    
 *                    
 *                    
 */
namespace ThreadedFileWrite
{
    /*
     * CLASS        : Run
     * 
     * DESCRIPTION  : This class is responsible for validating and handling inline arguments class and calls the test harness in response
     * 
     */
    internal class Run
    {
        const int MAXTHREADCOUNT = 5;
        internal void RunApp(string[]? args)
        {
            if(ValidateCommandArgs(args))
            {
                TestHarness mainHarness = new TestHarness();
                mainHarness.EstablishHarness(args);
            }

            //returns to main and exits
            return;

        }
        
        /*
         * METHOD       : ValidateCommandArgs
         * 
         * DESCRIPTION  : a method to validate commandline arguments before calling the testharness
         * 
         * PARAMETERS   : string[] args: commandline arguments.
         * 
         * RETURNS      : bool
         */
        internal bool ValidateCommandArgs(string[] args)
        {
            bool validArguments = true;
            const string TooFewArgsMsg = "\nError: Insufficient arguments provided. ";
            const string TooManyArgsMsg = "\nError: Too many arguments provided. ";
            const string HelpMsg = 
                "\n\nTo use the application, type: " +
                "\"ThreadedFile.exe [Path] [Size] [Threadcount]\"" +
                "\nWhere: [Path] is the name of the file to which the data will be written;" +
                "\n       [Size] is the number of characters (from 100000 to 20000000) to be written;" +
                "\n       [Threadcount] is the number of threads (from 1 to 5) to use to write the data\n";

            if(args.Length <= 0 )
            {
                UserInterface.Display_message(TooFewArgsMsg + HelpMsg);
                validArguments = false;
            }
            else
            {
                if (args[0].Contains("/?"))
                {
                    UserInterface.Display_message(HelpMsg);
                    validArguments = false;
                }
                else if(args.Length < 3)
                {
                    UserInterface.Display_message(TooFewArgsMsg + HelpMsg);
                    validArguments = false;
                }
                else if(args.Length > 3)
                {
                    UserInterface.Display_message(TooManyArgsMsg + HelpMsg);
                    validArguments = false;
                }
                //validate the actual content of the arguments, by this point there are 3 for sure
                else
                {
                    string? specifiedInvalidMsg = null;
                    string pathToCheck = args[0];
                    string? directoryToCheck = Path.GetDirectoryName(pathToCheck);

                    //args[1] check that the size entered is an int
                    if (!(int.TryParse(args[1], out int size)) || (size < 100000) || (size > 20000000))
                    {
                        //add to the invalid message
                        specifiedInvalidMsg += "The size of the file must be an integer between 100000 and 20000000 (inclusively). ";
                        validArguments = false;
                    }
                    //args[2] check that the number of threads input was an int 1-5 (inc)
                    if (!(int.TryParse(args[2], out int threadcount)) || (threadcount < 1 || threadcount > MAXTHREADCOUNT))
                    {
                        //add to the invalid message
                        specifiedInvalidMsg += "The threadcount must be an integer between 1 and 5 (inclusively). ";
                        validArguments = false;
                    }

                    //args[0] check that the path entered is valid:
                    //NOTE: cannot validate that the file creation will be successful without a try catch but can verify:

                    //if file path is whitepace or contains invalid path characters
                    if (pathToCheck.IsWhiteSpace() || pathToCheck.IndexOfAny(Path.GetInvalidPathChars()) != -1)
                    {
                        specifiedInvalidMsg += "The filepath specified contained invalid characters.";
                        validArguments = false;
                    }

                    //check if the directory can be accessed
                    if(!Directory.Exists(directoryToCheck))
                    {
                        specifiedInvalidMsg += "The directory you specified could not be found.";
                        validArguments = false;
                    }

                    //if args are valid thusfar, check if the file exists
                    if(validArguments)
                    {
                        if(File.Exists(pathToCheck))
                        {
                            UserInterface.Display_message($"\n'{pathToCheck}' already exists. would you like to overwrite it? (Y/n)");
                            ConsoleKeyInfo response = Console.ReadKey();
                            if(response.Key != ConsoleKey.Y)
                            {
                                specifiedInvalidMsg += "Could not overwrite existing file.";
                                validArguments = false;
                            }
                        }
                    }

                    if (!validArguments)
                    {
                        UserInterface.Display_message("\nError(s):\n" + specifiedInvalidMsg + HelpMsg);
                    }
                }
            }
            
            
            return validArguments; //true triggers the test harness, false exits program
        }


    }
}
