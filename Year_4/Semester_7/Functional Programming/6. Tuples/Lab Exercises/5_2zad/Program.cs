namespace _5_2zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int days = 31;
            (double, double, double)[] meteorology = new (double, double, double)[days];

            var rng = new Random(1);
            for (int i = 0; i < days; i++)
            {
                meteorology[i].Item1 = Math.Round(rng.NextDouble() * 8 + 5, 1);
                meteorology[i].Item2 = Math.Round(meteorology[i].Item1 + rng.NextDouble() * 10 + 3, 1);
                meteorology[i].Item3 = rng.Next(0, 3) == 0
                       ? Math.Round(rng.NextDouble() * 15, 1)
                       : 0;
            }

            double[] avgTemps = new double[days];
            double[] rains = new double[days];

            Console.WriteLine("Day | Min | Max | Avarage | Rain");
            for(int i = 0; i < days; i++)
            {
                avgTemps[i] = DailyAvarage(meteorology[i]);
                rains[i] = meteorology[i].Item3;
                Console.WriteLine($"{i+1,3} | {meteorology[i].Item1,5} | {meteorology[i].Item2,5} | {avgTemps[i],7:F2} | {rains[i],6}");
            }

            var summary = MonthSummary(avgTemps, rains);

            Console.WriteLine("Month summary:");
            Console.WriteLine($"Average Temperature:{summary.AvgTemp:F2} C");
            Console.WriteLine($"Min Temperature:{summary.MinTemp:F2} C");
            Console.WriteLine($"Max Temperature:{summary.MaxTemp:F2} C");
            Console.WriteLine($"Rains:{summary.TotalRain:F2} C");
        }

        static (double AvgTemp, double MinTemp,  double MaxTemp, double TotalRain) MonthSummary(double[] avgTemps, double[] rains)
        {
            return (avgTemps.Average(), avgTemps.Min(), avgTemps.Max(), rains.Sum());
        }

        static double DailyAvarage ((double Min, double Max, double Rain) day)
        {
            return (day.Min + day.Max) / 2;
        }
    }
}
