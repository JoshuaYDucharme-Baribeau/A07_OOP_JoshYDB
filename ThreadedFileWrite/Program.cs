namespace ThreadedFileWrite
{
    internal class Program
    {
        /*
            Author's notes: the program is most accurate when using only one thread, and was more accurate to ~36 chars before using threads.
            Additionally, after a certain number of threads (somewhere beyond 3) the benefit of speed for adding threads stagnates but continues to cause the accuracy to plummet.
         */

        static void Main(string[] args)
        {
            Run runProgram = new Run();
            runProgram.RunApp(args);
        }
    }
}
