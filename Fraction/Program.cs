using System;

public class Program
{
    public static void Main()
    {
        Fraction fraction1 = new Fraction(1, 2);
        Fraction fraction2 = new Fraction(3, 4);

        Console.WriteLine($"Fraction 1: {fraction1}");
        Console.WriteLine($"Fraction 2: {fraction2}");
        Console.WriteLine();

        Fraction product = fraction1 * fraction2;
        Console.WriteLine($"Multiplication: {product}");

        Fraction quotient = fraction1 / fraction2;
        Console.WriteLine($"Division: {quotient}");
    }
}
