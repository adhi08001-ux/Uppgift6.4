using System;

class Program
{
    static void Main()
    {
        Console.Write("Ange basen: ");
        double d1 = double.Parse(Console.ReadLine());

        Console.Write("Ange exponenten (positivt heltal): ");
        int i1 = int.Parse(Console.ReadLine());

        double d2 = Potens(d1, i1);
        Console.WriteLine($"{d1}^{i1} = {d2}");
    }

    static double Potens(double d3, int i1)
    {
        double d5 = 1;

        for (int i = 1; i <= i1; i++)
        {
            d5 *= d3;
        }

        return d5;
    }
}
