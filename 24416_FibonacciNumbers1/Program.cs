using System;
using System.Text;

namespace _24416_FibonacciNumbers1
{
    internal class Program
    {
        static Dictionary<Int32, Int32> f = new Dictionary<Int32, Int32>();
        static Int32 fibCount = 1;
        static Int32 fibonacciCount = 0;
        static void Main(string[] args)
        {
            Int32 n = Int32.Parse(Console.ReadLine());

            Int32 recursion = fib(n);
            Int32 DP = fibonacci(n);

            Console.WriteLine($"{fibCount} {fibonacciCount}");
        }

        static Int32 fib(Int32 n)
        {
            if (n == 1 || n == 2)
                return 1;

            else
            {
                fibCount++;
                return fib(n - 1) + fib(n - 2);
            }
        }

        static Int32 fibonacci(Int32 n)
        {
            f[1] = 1;
            f[2] = 1;

            for (Int32 i = 3; i <= n; i++)
            {
                fibonacciCount++;
                f[i] = f[i - 1] + f[i - 2];
            }

            return f[n];
        }
    }
}
