using System;
namespace Week1_Practice
{
    class Program
    {
        static void Main(string[] args)
        {
            Dumbbell[] dumbbells = new Dumbbell[15];
            for (int i = 0; i < 15; i++)
            {
                int g = i + 1;
                double w = 5 + 2.5 * i;
                dumbbells[i] = new Dumbbell();
                dumbbells[i].gear = g;
                dumbbells[i].weight = w;
            }
            for (int i = 0; i < dumbbells.Length; i++)
            {
                Console.WriteLine(
                    "档位：" + dumbbells[i].gear +
                    "，重量：" + dumbbells[i].weight + " kg"
                    );
            }
        }
    }
}