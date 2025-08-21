using System;
namespace BankingApp
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Enter your length of the rectangle : ");
            int length = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter your Width of the rectangle : ");
            int width = int.Parse(Console.ReadLine());
            Console.WriteLine("Rectangle area is " + CalculateArea3(length, width));
        }

        // non value returning method

        public static void CalculateArea()
        {
            int length = 10;
            int width = 20;
            int area = length * width;
            Console.WriteLine("Rectangle area is " + area);
        }

        // value returning method
        public static int CalculateArea2()
        {
            Console.WriteLine("Enter your length of the rectangle : ");
            int length = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter your Width of the rectangle : ");
            int width = int.Parse(Console.ReadLine());
            int area = length * width;

            return area;
        }

        public static int CalculateArea3(int length, int width)
        {

            
            int area = length * width;
            return area;

        }

    }

}
