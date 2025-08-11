using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Assignment7_OOP
{
    public static class Maths
    {
        public static int operationCount = 0;

        public static double Add(double num1,double num2)
        {
            operationCount++;
            return num1 + num2;
        }

        public static double Subtract(double num1, double num2)
        {
            operationCount++;
            return num1 - num2;
        }

        public static double Muliply(double num1,double num2)
        {
            operationCount++;
            return num2 * num1;
        }

        public static double Divide(double num1,double num2)
        {
            operationCount++;
            return num1 / num2; 
        }

        public static double Power(double num1,double num2)
        {
            operationCount++;
            return num1%num2;
        }

        public static double Average(string arr)
        {
            operationCount++;
            int[] array=arr.Split(" ",StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray(); // Convert string array to int array
            int sum = 0;
            for (int i = 0; i < array.Length; i++)
            {
                sum = sum + array[i];
            }

            return sum / array.Length;
        }

        public static void ShowOperationCount()
        {
            Console.WriteLine($"Total Operations Performed: {operationCount}");
        }
    }
}
