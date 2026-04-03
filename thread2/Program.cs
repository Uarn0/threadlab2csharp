using System;
using System.Threading;

class MinFinder
{
    private static int globalMinValue = int.MaxValue;
    private static int globalMinIndex = -1;
    private static readonly object lockObj = new object();

    class MinThread
    {
        private readonly int[] array;
        private readonly int start;
        private readonly int end;
        public Thread Thread { get; }

        public MinThread(int[] array, int start, int end)
        {
            this.array = array;
            this.start = start;
            this.end = end;
            Thread = new Thread(Run);
        }

        private void Run()
        {
            int localMin = int.MaxValue;
            int localIndex = -1;

            for (int i = start; i < end; i++)
            {
                if (array[i] < localMin)
                {
                    localMin = array[i];
                    localIndex = i;
                }
            }

            UpdateGlobalMin(localMin, localIndex);
        }
    }

    private static void UpdateGlobalMin(int value, int index)
    {
        lock (lockObj)
        {
            if (value < globalMinValue)
            {
                globalMinValue = value;
                globalMinIndex = index;
            }
        }
    }

    private static int[] GenerateArray(int size)
    {
        Random rnd = new Random();
        int[] arr = new int[size];
        for (int i = 0; i < size; i++)
            arr[i] = rnd.Next(1_000_000, 2_000_000);

        int randomIndex = rnd.Next(size);
        arr[randomIndex] = -(rnd.Next(1, 1_000_001));
        return arr;
    }

    static void Main()
    {
        Console.Write("Введіть кількість потоків: ");
        int parts = int.Parse(Console.ReadLine()!);

        int[] array = GenerateArray(100_000_000);

        var threads = new MinThread[parts];
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        for (int i = 0; i < parts; i++)
        {
            int start = (i * array.Length) / parts;
            int end = ((i + 1) * array.Length) / parts;
            threads[i] = new MinThread(array, start, end);
            threads[i].Thread.Start();
        }

        for (int i = 0; i < parts; i++)
            threads[i].Thread.Join();

        stopwatch.Stop();

        Console.WriteLine($"Потоків: {parts}, час виконання: {stopwatch.ElapsedMilliseconds} мс");
        Console.WriteLine($"Мінімальне значення: {globalMinValue}, Індекс: {globalMinIndex}");
    }
}
