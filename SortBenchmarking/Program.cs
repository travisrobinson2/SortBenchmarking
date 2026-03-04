using System;
using System.Diagnostics;

public class SearchBenchmark
{
    public static void BenchmarkSorts(int[] data, Action<int[]> sortMethod, string sortMethodName)
    {
        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();

        sortMethod(data);

        stopwatch.Stop();
        Console.WriteLine($"{sortMethodName} sorted in {stopwatch.Elapsed.TotalMilliseconds} ms");
    }

    public static void Main(string[] args)
    {
        int[] sizes = { 10000, 20000, 30000, 40000, 50000, 60000, 70000, 80000, 90000, 100000 };
        Random random = new Random();

        foreach (int size in sizes)
        {
            int[] data1 = new int[size];
            int[] data2 = new int[size];
            int[] data3 = new int[size];
            for (int i = 0; i < size; i++)
            {
                data1[i] = random.Next(1, 1000000);
            }

            Array.Copy(data1, data2, size);
            Array.Copy(data1, data3, size);

            Console.WriteLine($"\nArray Size: {size}");
            BenchmarkSorts(data1, BubbleSort, "Bubble Sort");
            BenchmarkSorts(data2, InsertionSort, "Insertion Sort");
            BenchmarkSorts(data3, MergeSort, "Merge Sort");
        }
    }
    public static void BubbleSort(int[] values)
    {
        throw new NotImplementedException();
    }

    public static void InsertionSort(int[] values)
    {
        throw new NotImplementedException();
    }
    public static void MergeSort(int[] values)
    {
        throw new NotImplementedException();
    }
}