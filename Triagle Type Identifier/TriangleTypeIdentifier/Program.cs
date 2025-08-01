using System;

internal class NewBaseType
{
    /// <summary>
    /// Compares two double values for equality with a small tolerance for floating-point precision
    /// </summary>
    static bool AreEqual(double a, double b)
    {
        const double tolerance = 1e-9;
        return Math.Abs(a - b) < tolerance;
    }

    /// <summary>
    /// Classifies the triangle based on the lengths of its sides
    /// </summary>
    static string ClassifyTriangle(double side1, double side2, double side3)
    {
        // Check for equilateral triangle (all sides equal)
        if (AreEqual(side1, side2) && AreEqual(side2, side3))
        {
            return "Equilateral";
        }
        // Check for isosceles triangle (two sides equal)
        else if (AreEqual(side1, side2) || AreEqual(side1, side3) || AreEqual(side2, side3))
        {
            return "Isosceles";
        }
        // Otherwise, it's a scalene triangle (no sides equal)
        else
        {
            return "Scalene";
        }
    }

    /// <summary>
    /// Checks if three sides can form a valid triangle using the triangle inequality theorem
    /// </summary>
    static bool IsValidTriangle(double a, double b, double c)
    {
        return (a + b > c) && (a + c > b) && (b + c > a);
    }
    static void Main()
    {
        Console.WriteLine("Triangle Type Classifier");
        Console.WriteLine("========================");

        try
        {
            // Get the three sides from user
            Console.Write("Enter the length of the first side: ");
            double side1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter the length of the second side: ");
            double side2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter the length of the third side: ");
            double side3 = Convert.ToDouble(Console.ReadLine());

            // Validate that all sides are positive
            if (side1 <= 0 || side2 <= 0 || side3 <= 0)
            {
                Console.WriteLine("Error: All sides must be positive numbers.");
                return;
            }

            // Check if the sides can form a valid triangle (triangle inequality)
            if (!IsValidTriangle(side1, side2, side3))
            {
                Console.WriteLine("Error: The given sides cannot form a valid triangle.");
                Console.WriteLine("The sum of any two sides must be greater than the third side.");
                return;
            }

            // Determine triangle type
            string triangleType = ClassifyTriangle(side1, side2, side3);

            // Display results
            Console.WriteLine($"\nTriangle sides: {side1}, {side2}, {side3}");
            Console.WriteLine($"Triangle type: {triangleType}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Please enter valid numeric values for the sides.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}

class TriangleClassifier : NewBaseType
{
}