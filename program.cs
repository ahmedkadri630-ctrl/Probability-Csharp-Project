namespace الدكتور_سمير_الموجي_جديد
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };
            int n = data.Length;

            // Sorting is required for Median, Percentiles, and Quartiles
            Array.Sort(data);

            // (i) Mean
            double sum = 0;
            foreach (var x in data) sum += x;
            double mean = sum / n;

            // (ii) Mode
            var counts = new Dictionary<double, int>();
            foreach (var x in data) counts[x] = counts.ContainsKey(x) ? counts[x] + 1 : 1;
            double mode = counts.OrderByDescending(x => x.Value).First().Key;

            // (iii) Median (P50 / Second Quartile)
            double median = data[12];

            // (iv) Variance
            double varianceSum = 0;
            foreach (var x in data) varianceSum += Math.Pow(x - mean, 2);
            double variance = varianceSum / n;

            // (v, vi, vii, viii, ix) Percentiles and Quartiles
            double p20 = data[(int)(0.20 * n)];
            double p50 = median;
            double q2 = median;
            double q1 = data[(int)(0.25 * n)]; // First Quartile (needed for IQR)
            double q3 = data[(int)(0.75 * n)]; // Third Quartile

            // (x) Range
            double range = data[n - 1] - data[0];

            // (xi) Interquartile Range (IQR)
            double iqr = q3 - q1;

            // (xii) Standard Deviation
            double stdDev = Math.Sqrt(variance);

            // (xiii) Summation of Deviations (Should be approx 0)
            double sumDeviations = 0;
            foreach (var x in data) sumDeviations += (x - mean);

            // 2) Outlier Check
            double lowerBound = q1 - (1.5 * iqr);
            double upperBound = q3 + (1.5 * iqr);

            // Output Results
            Console.WriteLine("--- Statistics Report ---");
            Console.WriteLine($"Mean: {mean:F2}");
            Console.WriteLine($"Mode: {mode}");
            Console.WriteLine($"Median: {median}");
            Console.WriteLine($"Variance: {variance:F2}");
            Console.WriteLine($"P20: {p20}");
            Console.WriteLine($"P50: {p50}");
            Console.WriteLine($"Third Quartile (Q3): {q3}");
            Console.WriteLine($"Second Quartile (Q2): {q2}");
            Console.WriteLine($"Range: {range}");
            Console.WriteLine($"IQR: {iqr}");
            Console.WriteLine($"Standard Deviation: {stdDev:F2}");
            Console.WriteLine($"Sum of Deviations: {sumDeviations:F2}");

            Console.WriteLine("\n--- Outlier Detection ---");
            foreach (var x in data)
            {
                if (x < lowerBound || x > upperBound)
                    Console.WriteLine($"{x} is an Outlier");
            }
            Console.ReadLine(); 
        }
    }
}
