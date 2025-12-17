using System;
 

namespace WhiteBoard
{
    public class Program
    {
        static void Main(string[] arg)
        {
            Console.WriteLine("Enter any number to begin");
            int input = int.Parse(Console.ReadLine());
            MyDivide(input); 
        }
        public static void MyDivide(int x)
        {
            if (x % 3 == 0 && x % 5 == 0) 
            {
                Console.WriteLine("FizzBuzz");
            }
            else if (x % 3 == 0)
            {
                Console.WriteLine("Fizz");
            }
            else if (x % 5 == 0)
            {
                Console.WriteLine("Buzz");
            }
            else
            {
                Console.WriteLine("Not divisible by 3 or 5");
            }
        }
    }
}