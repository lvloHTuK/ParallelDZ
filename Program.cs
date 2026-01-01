using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.ExceptionServices;
using System.Threading;
class Program
{
    static void Main(string[] args)
    {
        int amountIteration = 10000000;
        Stopwatch stopWatch = new Stopwatch();
        stopWatch.Start();
        NonParallel(amountIteration);
        stopWatch.Stop();
        var ts = stopWatch.ElapsedMilliseconds;
        Console.WriteLine(ts);

        stopWatch.Restart();
        ParallelThread(amountIteration);
        stopWatch.Stop();
        ts = stopWatch.ElapsedMilliseconds;
        Console.WriteLine(ts);

        stopWatch.Restart();
        LinqParallel(amountIteration);
        stopWatch.Stop();
        ts = stopWatch.ElapsedMilliseconds;
        Console.WriteLine(ts);
    }

    static void NonParallel(int iterations)
    {
        long sum = 0;
        for (int i = 0; i < iterations; i++)
        {
            sum += i;
        }
        Console.WriteLine($"NonParallel рещзультат: {sum}");
    }

    static void ParallelThread(int iterations)
    {
        int cores = Environment.ProcessorCount;
        int chunckSize = iterations / cores;
        var threads = new List<Thread>(cores);
        long total = 0;
        object lockObject = new object();

        for(int i = 0; i < cores; i++)
        {
            int start = (int)i * chunckSize;
            int end = (i == cores - 1) ? iterations : (int)(start + chunckSize);

            Thread t = new(() =>
            {
                long localSum = 0;
                for (int i = start; i < end; i++)
                {
                    localSum += i;
                }
                lock (lockObject)
                {
                    total += localSum;
                }
            });

            threads.Add(t);
            t.Start();
        }

        foreach(Thread t in threads)
        {
            t.Join();
        }
        Console.WriteLine($"ParallelThread результат: {total}");
    }

    static void LinqParallel(int iterations)
    {
        IEnumerable<int> numbers = Enumerable.Range(0, iterations);
        
        var sum = numbers.AsParallel().Select(n => (long)n).Sum();
        
        Console.WriteLine($"LINQ Parallel результат: {sum}");
    }
}