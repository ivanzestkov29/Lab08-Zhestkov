using System;

class Program
{
    static void Main()
    {
        int positiveCount = 0;
        Console.Write("Введите число (0 — завершить): ");
        int number = int.Parse(Console.ReadLine()!);
        while (number != 0)
        {
            if (number > 0)
            {
                positiveCount++;
            }
            Console.Write("Введите следующее число: ");
            number = int.Parse(Console.ReadLine()!);
        }
        Console.WriteLine($"Количество положительных чисел: {positiveCount}");
    }
}