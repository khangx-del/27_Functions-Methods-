using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _27_Functions__Methods_
{
    internal class Program
    {
        class MathOperations
        {
            public int Add(int a, int b)
            {
                return a + b;
            }
            public int Subtract(int a, int b)
            {
                return a - b;
            }
            public int Multiply(int a, int b)
            {
                return a * b;
            }
            public double Divide(int num1, int num2)
            {
                if (num2 == 0)
                {
                    throw new DivideByZeroException("Denominator cannot be zero.");
                }
                return (double)num1 / num2;
            }   
            public double Power(double baseNumber, double exponent)
            {
                return Math.Pow(baseNumber, exponent);
            }
        }

        static void Main(string[] args)
        {
            MathOperations MO = new MathOperations();

            Console.Write("Enter first number: ");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter second number: ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Addition Result: {num1} + {num2} = {MO.Add(num1,num2)}");
            Console.WriteLine();
            Console.WriteLine($"Subtraction Result: {num1} - {num2} = {MO.Subtract(num1, num2)}");
            Console.WriteLine();
            Console.WriteLine($"Multiplication Result: {num1} * {num2} = {MO.Multiply(num1, num2)}");
            Console.WriteLine();

            try
            {
                Console.WriteLine($"Division: {num1} / {num2} = {MO.Divide(num1, num2)}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine();
            Console.WriteLine($"Power Result: {num1} ^ {num2} = {MO.Power(num1, num2)}");
        }
    }
}
