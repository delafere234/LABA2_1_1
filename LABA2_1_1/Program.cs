using System;
using System.Diagnostics;
using System.Threading;

class PrimeCounterLock
{
    private static int totalPrimes = 0;
    private static readonly object lockObj = new object();
    private const int RangeStart = 1;
    private const int RangeEnd = 10000;
    private const int ThreadCount = 4;

    static void Main()
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        Thread[] threads = new Thread[ThreadCount];
        int step = (RangeEnd - RangeStart + 1) / ThreadCount;

        for (int i = 0; i < ThreadCount; i++)
        {
            int start = RangeStart + i * step;
            int end = (i == ThreadCount - 1) ? RangeEnd : start + step - 1;
            int threadId = i + 1;

            threads[i] = new Thread(() => CountPrimes(start, end, threadId));
            threads[i].Start();
        }

        foreach (var t in threads)
            t.Join();

        stopwatch.Stop();

        Console.WriteLine($"\nПростых чисел в [{RangeStart}, {RangeEnd}]: {totalPrimes}");
        Console.WriteLine($"Время: {stopwatch.ElapsedMilliseconds} мс");
    }

    static bool IsPrime(int number)
    {
        if (number < 2) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;
        int limit = (int)Math.Sqrt(number);
        for (int i = 3; i <= limit; i += 2)
            if (number % i == 0) return false;
        return true;
    }

    static void CountPrimes(int start, int end, int threadId)
    {
        for (int num = start; num <= end; num++)
        {
            lock (lockObj)
                Console.WriteLine($"Поток {threadId} проверяет {num}");

            if (IsPrime(num))
            {
                lock (lockObj)
                {
                    totalPrimes++;
                    Console.WriteLine($"Поток {threadId} нашёл простое: {num}");
                }
            }
        }

        lock (lockObj)
            Console.WriteLine($"Поток {threadId} завершил [{start}–{end}]");
    }
}

/*

class PrimeCounterMutex
{
    private static int totalPrimes = 0;
    private static readonly Mutex mutex = new Mutex();
    private const int RangeStart = 1;
    private const int RangeEnd = 10000;
    private const int ThreadCount = 4;

    static void Main()
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        Thread[] threads = new Thread[ThreadCount];
        int step = (RangeEnd - RangeStart + 1) / ThreadCount;

        for (int i = 0; i < ThreadCount; i++)
        {
            int start = RangeStart + i * step;
            int end = (i == ThreadCount - 1) ? RangeEnd : start + step - 1;
            int threadId = i + 1;

            threads[i] = new Thread(() => CountPrimes(start, end, threadId));
            threads[i].Start();
        }

        foreach (var t in threads)
            t.Join();

        stopwatch.Stop();

        Console.WriteLine($"\nПростых чисел в [{RangeStart}, {RangeEnd}]: {totalPrimes}");
        Console.WriteLine($"Время: {stopwatch.ElapsedMilliseconds} мс");
    }

    static bool IsPrime(int number)
    {
        if (number < 2) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;
        int limit = (int)Math.Sqrt(number);
        for (int i = 3; i <= limit; i += 2)
            if (number % i == 0) return false;
        return true;
    }

    static void CountPrimes(int start, int end, int threadId)
    {
        for (int num = start; num <= end; num++)
        {
            mutex.WaitOne();
            try
            {
                Console.WriteLine($"Поток {threadId} проверяет {num}");
            }
            finally
            {
                mutex.ReleaseMutex();
            }

            if (IsPrime(num))
            {
                mutex.WaitOne();
                try
                {
                    totalPrimes++;
                    Console.WriteLine($"Поток {threadId} нашёл простое: {num}");
                }
                finally
                {
                    mutex.ReleaseMutex();
                }
            }
        }

        mutex.WaitOne();
        try
        {
            Console.WriteLine($"Поток {threadId} завершил [{start}–{end}]");
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }
}*/



/*

class PrimeCounterSemaphore
{
    private static int totalPrimes = 0;
    private static readonly SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);
    private const int RangeStart = 1;
    private const int RangeEnd = 10000;
    private const int ThreadCount = 4;

    static void Main()
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        Thread[] threads = new Thread[ThreadCount];
        int step = (RangeEnd - RangeStart + 1) / ThreadCount;

        for (int i = 0; i < ThreadCount; i++)
        {
            int start = RangeStart + i * step;
            int end = (i == ThreadCount - 1) ? RangeEnd : start + step - 1;
            int threadId = i + 1;

            threads[i] = new Thread(() => CountPrimes(start, end, threadId));
            threads[i].Start();
        }

        foreach (var t in threads)
            t.Join();

        stopwatch.Stop();

        Console.WriteLine($"\nПростых чисел в [{RangeStart}, {RangeEnd}]: {totalPrimes}");
        Console.WriteLine($"Время: {stopwatch.ElapsedMilliseconds} мс");
    }

    static bool IsPrime(int number)
    {
        if (number < 2) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;
        int limit = (int)Math.Sqrt(number);
        for (int i = 3; i <= limit; i += 2)
            if (number % i == 0) return false;
        return true;
    }

    static void CountPrimes(int start, int end, int threadId)
    {
        for (int num = start; num <= end; num++)
        {
            semaphore.Wait();
            try
            {
                Console.WriteLine($"Поток {threadId} проверяет {num}");
            }
            finally
            {
                semaphore.Release();
            }

            if (IsPrime(num))
            {
                semaphore.Wait();
                try
                {
                    totalPrimes++;
                    Console.WriteLine($"Поток {threadId} нашёл простое: {num}");
                }
                finally
                {
                    semaphore.Release();
                }
            }
        }

        semaphore.Wait();
        try
        {
            Console.WriteLine($"Поток {threadId} завершил [{start}–{end}]");
        }
        finally
        {
            semaphore.Release();
        }
    }
}*/
