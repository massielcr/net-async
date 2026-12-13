using System.Runtime.CompilerServices;
using SystemParallelClass;

class Program
{
    static async Task Main()
    {
        while (true)
        {
            Console.WriteLine("OPTIONS:");
            Console.WriteLine("[1]   - Parallel");
            Console.WriteLine("[2]   - Parallel - For");
            Console.WriteLine("[3]   - Parallel - For     - Break");
            Console.WriteLine("[4]   - Parallel - For     - Stop");            
            Console.WriteLine("[5]   - Parallel - For     - ParallelOptions - Cancellation");
            Console.WriteLine("[6]   - Parallel - For     - ParallelOptions - MaxDegreeOfParallelism");
            Console.WriteLine("[7]   - Parallel - For     - ParallelOptions - MaxDegreeOfParallelism - State");
            Console.WriteLine("[8]   - Parallel - For     - ParallelOptions - TaskScheduler");
            Console.WriteLine("[9]   - Parallel - ForEach - Local State");
            Console.WriteLine("[10]  - Parallel - ForEach - Partitioner");
            Console.WriteLine("[11]  - Parallel - ForEach - ReadCharacters");
            Console.WriteLine("[12]  - Parallel - Invoke");

            string ? key = Console.ReadLine();

            int[] input = { 4, 1, 6, 2, 9, 5, 10, 3 };

            switch (key)
            {
                case "1":
                    ParallelClass.RunParallel(3);
                    goto default;
                case "2":
                    ParallelClass.RunParallelFor(5);
                    goto default;
                case "3":
                    ParallelClass.RunParallelForBreak(50, 1, 15, 500);
                    ParallelClass.RunParallelForBreak(15, 1, 15, 1000);
                    goto default;
                case "4":
                    ParallelClass.RunParallelForStop(50, 1, 15, 500);
                    ParallelClass.RunParallelForStop(15, 1, 15, 1000);
                    goto default;
                case "5":
                    ParallelClass.RunParallelForCancellation(0, 10, 2);
                    goto default;
                case "6":
                    ParallelClass.RunParallelForMaxDegreeOfParallelism(0, 10, 2);
                    goto default;
                case "7":
                    ParallelClass.RunParallelForMaxDegreeOfParallelismWithState(0, 10, 2);
                    goto default;
                case "8":
                    ParallelClass.RunParallelForTaskScheduler(0, 10);
                    goto default;
                case "9":                    
                    ParallelClass.RunParallelForEachLocalState(input);
                    goto default;
                case "10":
                    ParallelClass.RunParallelForEachPartitioner(0, 100000);
                    goto default;
                case "11":
                    string path = Path.Combine(GetCurrentFolder(), "files", "CallOfTheWild.txt");
                    await ParallelClass.RunParallelForEachReadCharacters(path);
                    goto default;
                case "12":
                    ParallelClass.RunParallelInvoke();
                    goto default;
                default:
                    Console.WriteLine();
                    break;
            }
        }
    }

    static string GetCurrentFolder([CallerFilePath] string path = "") => Path.GetDirectoryName(path)!;
}