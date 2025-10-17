using System;
using System.Runtime.Remoting.Metadata.W3cXsd2001;

class Program
{
    static void Main(string[] args)
    {
      
    }

    static void Task1()
    {
        Console.Write("Enter a positive integer: ");
        int number = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= number; i++)
        {
            if (number % i == 0)
            {
                Console.Write(i + " ");
            }
        }
    }

    static void t2()
    {
        Console.WriteLine("Prime numbers between 1 and 1000000:");
        for (int n = 2; n <= 100; n++)
        {
            bool prime = true;
            for (int d = 2; d < n; d++)
            {
                if (n % d == 0)
                {
                    prime = false;
                    break;
                }
            }
            if (prime)
            {
                Console.Write(n + " ");
            }
        }
    }


    static void Task3()
    {
        for (int n = 1; n <= 10000; n++)
        {
            int sum = 0;
            for (int d = 1; d < n; d++)
            {
                if (n % d == 0)
                {
                    sum = sum + d;
                }
            }
            if (sum == n)
            {
                Console.WriteLine(n);
            }
        }
    }
}