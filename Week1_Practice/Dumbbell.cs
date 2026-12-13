using System;
namespace Week1_Practice
{
    class Dumbbell
    {
        public int gear;
        public double weight;
        public double GearToWeight(int g)
        {
            return 5 + 2.5 * (g - 1);
        }
        public int WeightToGear(double w)
        {
            int g = (int)Math.Round((w - 5) / 2.5) + 1;
            if (g < 1) g = 1;
            if (g > 15) g = 15;
            return g;
        }
    }
}