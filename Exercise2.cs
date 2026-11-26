using System;
class Program
{
    static void Main()
    {
        for (int i = 1; i <= 20; i++)
        {
            if (i % 3 == 0)
            {
                Console.WriteLine("Fizz");
            }
            else
            {
                Console.WriteLine(i);
            }
        }
        Console.ReadKey();
    }
}