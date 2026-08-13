using System;

namespace RectangleArea
{
    class Rectangle
    {
        static void Main(string[] args)
        {
            Console.Write("Enter length: ");
            int length = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Width: ");
            int width = Convert.ToInt32(Console.ReadLine());
            int area = length * width;
            Console.WriteLine("Area: " + area);
        }
    }
}