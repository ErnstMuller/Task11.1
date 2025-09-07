using System;


class Program
{
    static void PrintArray(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            Console.Write(array[i]);
            if (i < array.Length - 1)
                Console.Write(", ");
        }
        Console.WriteLine();
    }

    static void Main()
    {
        Console.Write("Введите целое положительное число n: ");
        int n = int.Parse(Console.ReadLine());

        int[] triangularNumbers = new int[n];

        triangularNumbers[0] = 1;
        for (int i = 1; i < n; i++)
        {
            triangularNumbers[i] = triangularNumbers[i - 1] + i + 1;
        }

        Console.WriteLine("Массив треугольных чисел:");
        PrintArray(triangularNumbers);
    }
}