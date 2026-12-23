using System;

class Program
{
    static void Main()
    {
        int i = 1;
        int sum = 0;
        while (i <= 5)
        {
            sum += i;
            i++;
        }
        Console.WriteLine($"Сумма: {sum}");
    }
}