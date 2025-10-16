using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter the radius: ");
        double r = Convert.ToDouble(Console.ReadLine());

        double perimeter = 2 * 3.14 * r;
        double area = 3.14 * r * r;

        Console.WriteLine("Perimeter = " + perimeter);
        Console.WriteLine("Area = " + area);
    }
}