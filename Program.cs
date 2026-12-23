using System;

class Program
{
    static void Main()
    {
        int i = 1;
        int count = 0;
        while (i <= 30)
        {
            if (i % 2 == 0)
            {
                count++;
            }
            i++;
        }
        Console.WriteLine($"Количество чисел: {count}");
    }
}