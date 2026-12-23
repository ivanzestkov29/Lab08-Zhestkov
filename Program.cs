using System;

class Program
{
    static void Main()
    {
        int sum = 0;
        int count = 0;
        Console.Write("Введите число (0 — завершить): ");
        int number = int.Parse(Console.ReadLine()!);
        while (number != 0)
        {
            sum += number;
            count++;
            Console.Write("Введите следующее число: ");
            number = int.Parse(Console.ReadLine()!);
        }
        Console.WriteLine($"Сумма введённых чисел: {sum}");
        Console.WriteLine($"Количество чисел: {count}");
    }
}