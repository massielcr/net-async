using System.Collections.Concurrent;
using System.Diagnostics;

namespace SystemParallelClass
{
    internal static class ParallelClass
    {
        public static void RunParallel(int upperBound)
        {
            Console.WriteLine("1. Implement the Action");
            Action<int> action = (n) =>
            {
                Console.WriteLine($"Current {n}");
            };

            Console.WriteLine($"2. Implement Parallel passing Action<int> {upperBound} times");
            Parallel.For(0, upperBound, action);

            Console.WriteLine($"3. Implement Parallel passing a delegate {upperBound} times");
            Parallel.For(0, upperBound, delegate (int i)
            {
                action(i);
            });

            Console.WriteLine($"4. Implement Parallel passing a lambda {upperBound} times");
            Parallel.For(0, upperBound, i =>
            {
                action(i);
            });
        }

        public static void RunParallelFor(int upperBound)
        {
            Console.WriteLine($"Main Thread: {Environment.CurrentManagedThreadId}");

            Console.WriteLine($"Start the Parallel.For from 0 to {upperBound}");

            int compareTo = 50;

            ParallelLoopResult result = Parallel.For(0, upperBound, i =>
            {
                int value = Random.Shared.Next(80);

                if (value > compareTo)
                {
                    Console.WriteLine($"Comparison success at {i} with value {value}");
                }                
            });

            Console.WriteLine($"Result: {(result.IsCompleted ? "Completed" : "Not Completed")} - LowestBreakIteration: {result.LowestBreakIteration}");
        }

        public static void RunParallelForBreak(int breakIndexUpperBound, int lowerBound, int upperBound, int delayUpperBound)
        {
            Console.WriteLine($"Main Thread: {Environment.CurrentManagedThreadId}");

            Console.WriteLine($"1. Generate breakIndex");
            int breakIndex = Random.Shared.Next(1, breakIndexUpperBound);

            Console.WriteLine($"2. Start the Parallel.For from {lowerBound} to {upperBound} with breakIndex {breakIndex}");
            ParallelOptions options = new() { MaxDegreeOfParallelism = 2 };
            var result = Parallel.For(lowerBound, upperBound, options, (i, state) =>
            {
                Console.WriteLine($"Task: {Task.CurrentId} Thread: {Environment.CurrentManagedThreadId} i: {i}");

                if (state.ShouldExitCurrentIteration && i > state.LowestBreakIteration)
                {
                    return;
                }

                int delay = Random.Shared.Next(200, delayUpperBound);

                Thread.Sleep(delay);                

                if (i == breakIndex)
                {
                    Console.WriteLine($"Break in iteration {i}");
                    state.Break();
                }
            });

            Console.WriteLine("3. Display the Results");
            if (result.IsCompleted)
            {
                Console.WriteLine("Completed Iteration");
            }
            else if (result.LowestBreakIteration is not null)
            {
                Console.WriteLine("Broken Iteration");
            }
            else
            {
                Console.WriteLine("Stopped Iteration");
            }
        }

        public static void RunParallelForStop(int breakIndexUpperBound, int lowerBound, int upperBound, int delayUpperBound)
        {
            Console.WriteLine($"Main Thread: {Environment.CurrentManagedThreadId}");

            Console.WriteLine("1. Generate stopIndex");
            int stopIndex = Random.Shared.Next(1, breakIndexUpperBound);

            Console.WriteLine($"Start an iteration from {lowerBound} to {upperBound} with stopIndex {stopIndex}");
            ParallelOptions options = new() { MaxDegreeOfParallelism = 2 };
            var result = Parallel.For(lowerBound, upperBound, options, (i, state) =>
            {
                Console.WriteLine($"Task: {Task.CurrentId} Thread: {Environment.CurrentManagedThreadId} i: {i}");

                int delay = Random.Shared.Next(200, delayUpperBound);

                Thread.Sleep(delay);

                if (state.IsStopped)
                {
                    return;
                }

                if (i == stopIndex)
                {
                    Console.WriteLine($"Stopped in iteration {i}");
                    state.Stop();
                }
            });

            Console.WriteLine("3. Display the Results");
            if (result.IsCompleted)
            {
                Console.WriteLine("Completed Iteration");
            }
            else if (result.LowestBreakIteration is not null)
            {
                Console.WriteLine("Broken Iteration");
            }
            else
            {
                Console.WriteLine("Stopped Iteration");
            }
        }

        public static void RunParallelForCancellation(int lowerBound, int upperBound, int cancellationIndex)
        {
            Console.WriteLine($"Main Thread: {Environment.CurrentManagedThreadId}");

            Console.WriteLine($"1. Create the ParallelOptions and pass the CancellationTokenSource");
            CancellationTokenSource cancellationTokenSource = new();
            ParallelOptions options = new() { CancellationToken = cancellationTokenSource.Token };

            Console.WriteLine($"2. Start an iteration from {lowerBound} to {upperBound} that will cancell at {cancellationIndex}");
            try
            {
                ParallelLoopResult result = Parallel.For(lowerBound, upperBound, options, (i, state) =>
                {
                    Console.WriteLine($"Thread: {Environment.CurrentManagedThreadId} - Task: {Task.CurrentId} Iteration: {i}");

                    if (i == cancellationIndex)
                    {
                        cancellationTokenSource.Cancel();
                    }

                    int localResult = 0;
                    for (int j = 0; j < 10; j++)
                    {
                        localResult += Random.Shared.Next(100);

                        //simulate long running
                        Thread.Sleep(localResult);
                    }

                    Console.WriteLine($"Thread: {Environment.CurrentManagedThreadId} - Task: {Task.CurrentId} Iteration: {i} Result: {localResult}");
                });

                if (result.IsCompleted)
                {
                    Console.WriteLine("3. COMPLETED");
                }
            }            
            catch(OperationCanceledException ex)
            {
                Console.WriteLine($"Operation was cancelled : {ex.Message}");
            }
            catch (AggregateException ex)
            {
                Console.WriteLine($"An error ocurred {ex.Message}");
            }
            finally
            {
                cancellationTokenSource.Dispose();
            }
        }

        public static void RunParallelForMaxDegreeOfParallelism(int lowerBound, int upperBound, int maxDegreeOfParallelism)
        {
            Console.WriteLine($"Main Thread: {Environment.CurrentManagedThreadId}");

            Console.WriteLine($"1. Create the ParallelOptions and pass the MaxDegreeOfParallelism: {maxDegreeOfParallelism}");
            ParallelOptions options = new() { MaxDegreeOfParallelism = maxDegreeOfParallelism };

            Console.WriteLine($"2. Start an iteration from {lowerBound} to {upperBound} with a MaxDegreeOfParallelism of {maxDegreeOfParallelism}");
            try
            {
                ParallelLoopResult result = Parallel.For(lowerBound, upperBound, options, (i) =>
                {
                    Console.WriteLine($"Thread: {Environment.CurrentManagedThreadId} Task: {Task.CurrentId} Iteration: {i}");
                });

                if (result.IsCompleted)
                {
                    Console.WriteLine("3. COMPLETED");
                }
            }
            catch(AggregateException ex)
            {
                Console.WriteLine($"An error ocurred: {ex.Message}");
            }            
        }

        public static void RunParallelForMaxDegreeOfParallelismWithState(int lowerBound, int upperBound, int maxDegreeOfParallelism)
        {
            Console.WriteLine($"Main Thread: {Environment.CurrentManagedThreadId}");

            Console.WriteLine("1. Define and Implement an Func<int,int>");
            Func<int, int> Compute = (n) =>
            {
                Thread.Sleep(500);
                return Random.Shared.Next(n);
            };

            Console.WriteLine($"1. Create the ParallelOptions and pass the MaxDegreeOfParallelism: {maxDegreeOfParallelism}");
            ParallelOptions options = new() { MaxDegreeOfParallelism = maxDegreeOfParallelism };

            Console.WriteLine($"2. Start an iteration from {lowerBound} to {upperBound} with a MaxDegreeOfParallelism of {maxDegreeOfParallelism}");
            try
            {
                int totalSum = 0;
                ParallelLoopResult result = Parallel.For(lowerBound, upperBound, options, 
                    () => 0, 
                    (i, loop, state) =>
                    {
                        int current = Compute(i);

                        Console.WriteLine($"Thread: {Environment.CurrentManagedThreadId} Task: {Task.CurrentId} Iteration: {i} State: {state} Current: {current}");

                        return state + current;
                    },
                    state => Interlocked.Add(ref totalSum, state)
                 );

                Console.WriteLine($"3. COMPLETED - Result: {totalSum}");
            }
            catch(AggregateException ex)
            {
                Console.WriteLine($"An error ocurred: {ex.Message}");
            }            
        }

        public static void RunParallelForTaskScheduler(int lowerBound, int upperBound)
        {
            Console.WriteLine($"Main Thread: {Environment.CurrentManagedThreadId}");

            Console.WriteLine($"1. Create the ParallelOptions and pass the TaskScheduler: TwoThreadTaskScheduler");
            ParallelOptions options = new() { TaskScheduler = new TwoThreadTaskScheduler() };

            Console.WriteLine($"Start an iteration from {lowerBound} to {upperBound} with the TaskScheduler: TwoThreadTaskScheduler");
            try
            {
                ParallelLoopResult result = Parallel.For(lowerBound, upperBound, options, i =>
                {
                    Console.WriteLine($"Thread: {Environment.CurrentManagedThreadId} Task: {Task.CurrentId} Iteration: {i}");
                });

                Console.WriteLine($"3. {(result.IsCompleted ? "COMPLETED" : "NOT COMPLETED")}");

            }
            catch(AggregateException ex)
            {
                Console.WriteLine($"An Error Ocurred: {ex.Message}");
            }
        }

        public static void RunParallelForEachLocalState(int[] input)
        {
            Console.WriteLine($"Main Thread: {Environment.CurrentManagedThreadId}");

            Console.WriteLine($"1. Start iterating through the input with {input.Length} elements");            
            try
            {
                int sum = 0;

                Parallel.ForEach(input,
                                 () => 0,
                                 (n, loopState, localSum) =>
                                 {
                                     localSum += n;

                                     Console.WriteLine($"Thread: {Environment.CurrentManagedThreadId} Task: {Task.CurrentId} Element: {n} localSum: {localSum}");

                                     return localSum;
                                 },
                                 (localSum) => Interlocked.Add(ref sum, localSum)
                        );

                Console.WriteLine($"2. COMLETED - sum: {sum}");
            }
            catch(AggregateException ex)
            {
                Console.WriteLine($"An error ocurred: {ex.Message}");
            }
        }

        public static void RunParallelForEachPartitioner(int lowerBound, int upperBound)
        {
            Console.WriteLine($"Main Thread: {Environment.CurrentManagedThreadId}");

            Stopwatch? stopwatch = null;
            

            Console.WriteLine($"1. Sequential from {lowerBound} to {upperBound}");
            long sum = 0;
            stopwatch = Stopwatch.StartNew();
            for(int i = lowerBound; i < upperBound; i++) { sum += i; }
            stopwatch.Stop();
            Console.WriteLine($"Result: {sum} Time: {stopwatch.ElapsedMilliseconds} ms");


            Console.WriteLine($"2. Parallel.For from {lowerBound} to {upperBound}");
            sum = 0;
            stopwatch = Stopwatch.StartNew();
            Parallel.For(lowerBound, upperBound, i => { Interlocked.Add(ref sum, i); });
            stopwatch.Stop();
            Console.WriteLine($"Result: {sum} Time: {stopwatch.ElapsedMilliseconds} ms");


            Console.WriteLine($"3. Parallel.For with locals from {lowerBound} to {upperBound}");
            sum = 0;
            stopwatch = Stopwatch.StartNew();
            Parallel.For(lowerBound, upperBound, () => 0, (i, state, prevLocal) => { prevLocal += i; return prevLocal; }, local => Interlocked.Add(ref sum, local));
            stopwatch.Stop();
            Console.WriteLine($"Result: {sum} Time: {stopwatch.ElapsedMilliseconds} ms");


            Console.WriteLine($"4. Parallel.ForEach Partitioner from {lowerBound} to {upperBound}");
            sum = 0;
            stopwatch = Stopwatch.StartNew();
            Parallel.ForEach(Partitioner.Create(lowerBound, upperBound), (range) => 
            {
                long local = 0;
                for(long i = range.Item1; i < range.Item2; i++) { local += 1; }
                Interlocked.Add(ref sum, local); 
            });
            stopwatch.Stop();
            Console.WriteLine($"Result: {sum} Time: {stopwatch.ElapsedMilliseconds} ms");
        }

        public static async Task RunParallelForEachReadCharacters(string path)
        {
            Console.WriteLine($"Main Thread: {Environment.CurrentManagedThreadId}");

            Console.WriteLine("1. Create an Func<string, Task<string>> to Read the Characters");
            Func<string, Task<string>> ReadCharacters = async (path) =>
            {
                String text;
                using (StreamReader sr = new(path))
                {
                    text = await sr.ReadToEndAsync();
                }
                return text;
            };
            string characters = await ReadCharacters(path);

            Console.WriteLine("2. Start the Parallel.ForEach to count Vowels and NonWhiteSpace");
            int vowelsCount = 0;
            int nonWhiteSpaceCount = 0;

            ParallelLoopResult result = Parallel.ForEach(characters, (ch) =>
            {
                char current = Char.ToUpper(ch);
                if ("AEIOU".IndexOf(current) >= 0)
                {
                    Interlocked.Increment(ref vowelsCount);
                }
                if (!Char.IsWhiteSpace(ch))
                {
                    Interlocked.Increment(ref nonWhiteSpaceCount);
                }
            });

            Console.WriteLine("3. Display Results:");
            Console.WriteLine($" Total characters:      {characters.Length,10}");
            Console.WriteLine($" Total vowels:          {vowelsCount,10}");
            Console.WriteLine($" Total non-white-space: {nonWhiteSpaceCount,10}");
        }

        public static void RunParallelInvoke()
        {
            Console.WriteLine($"Main Thread: {Environment.CurrentManagedThreadId}");

            Console.WriteLine("1. Create the alpha Action");
            Action alpha = () =>
            {
                Console.WriteLine($"Thread: {Environment.CurrentManagedThreadId} Method=alpha");
            };

            Console.WriteLine("2. Run the alpha Action, a beta lambda, and a gamma delegate");
            try
            {
                Parallel.Invoke(
                    alpha,
                    () =>
                    {
                        Console.WriteLine($"Thread: {Environment.CurrentManagedThreadId} Method=beta");
                    },
                    delegate ()
                    {
                        Console.WriteLine($"Thread: {Environment.CurrentManagedThreadId} Method=gamma");
                    }
                    );
            }
            catch(AggregateException ex)
            {
                Console.WriteLine($"An Error Ocurred: {ex.Message}");
            }
        }
    }
}
