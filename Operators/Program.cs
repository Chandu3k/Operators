using System;

namespace Operators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a first Value");
            String first = Console.ReadLine();
            long a = Convert.ToInt64(first);

            Console.WriteLine("Enter a Second Value");
            long b = Convert.ToInt64(Console.ReadLine());

            long c = a + b;
            long x = a - b;
            long y = a * b;
            long z = a / b;
            long k = (a % b);
            Console.WriteLine("The value of {0}+{1}={2}", a, b, c);//addition
            Console.WriteLine("{0}-{1}={2}", a, b, x);// Subtraction
            Console.WriteLine("{0}*{1}={2}", a, b, y);//Multiplication
            Console.WriteLine("{0}/{1}={2}", a, b, z);//DIvision
            Console.WriteLine("{0}%{1}={2}", a, b, k);// Remainder
            Console.WriteLine("Post Increment  "+ (a++ , b++));
            Console.WriteLine("Pre Increment  "+ (++a , ++b));
            Console.WriteLine("Post Decrement  "+(a-- , b--));
            Console.WriteLine("Pre Decrement  "+ (--a , --b));






        }
    }
}
