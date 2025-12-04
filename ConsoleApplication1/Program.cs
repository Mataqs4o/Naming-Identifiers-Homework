using System;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main(string[] args)
        {
            double[,] a = { { 1, 3 }, { 5, 7 } };
            double[,] b = { { 4, 2 }, { 1, 5 } };

            double[,] c = MultiplyMatrices(a, b);

            Console.WriteLine("Matrix A:");
            PrintMatrix(a);
            Console.WriteLine();

            Console.WriteLine("Matrix B:");
            PrintMatrix(b);
            Console.WriteLine();

            Console.WriteLine("A × B:");
            PrintMatrix(c);
            Console.WriteLine();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        static double[,] MultiplyMatrices(double[,] left, double[,] right)
        {
            if (left.GetLength(1) != right.GetLength(0))
                throw new ArgumentException("Matrix dimensions are not compatible for multiplication.");

            int rows = left.GetLength(0);
            int cols = right.GetLength(1);
            int inner = left.GetLength(1);

            var result = new double[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < inner; k++)
                        sum += left[i, k] * right[k, j];
                    result[i, j] = sum;
                }
            }

            return result;
        }

        static void PrintMatrix(double[,] m)
        {
            int rows = m.GetLength(0);
            int cols = m.GetLength(1);

            
            int[] widths = new int[cols];
            for (int j = 0; j < cols; j++)
            {
                int max = 0;
                for (int i = 0; i < rows; i++)
                {
                    string s = m[i, j].ToString("G6");
                    if (s.Length > max) max = s.Length;
                }
                widths[j] = max;
            }

            for (int i = 0; i < rows; i++)
            {
                Console.Write("| ");
                for (int j = 0; j < cols; j++)
                {
                    string s = m[i, j].ToString("G6");
                    Console.Write(s.PadLeft(widths[j]));
                    if (j < cols - 1) Console.Write("  ");
                }
                Console.WriteLine(" |");
            }
        }
    }
}