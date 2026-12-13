using System;

namespace Week2_Practice
{
    class Dumbbell
    {
        public int gear;
        public double weight;
        public int count;

        public double GearToWeight(int g)
        {
            return 5 + 2.5 * (g - 1);
        }
    }
}