using System;

namespace CarArrayAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Step 1: Declare arrays
            string[] carMake = new string[5];
            string[] carModel = new string[5];
            double[] carCost = new double[5];

            // Step 2: Input data from user
            Console.WriteLine("Enter details for 5 cars:\n");

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Car #{i + 1}");

                Console.Write("Enter car make: ");
                carMake[i] = Console.ReadLine() ?? "";

                Console.Write("Enter car model: ");
                carModel[i] = Console.ReadLine() ?? "";

                Console.Write("Enter car cost: ");
                while (!double.TryParse(Console.ReadLine(), out carCost[i]) || carCost[i] < 0)
                {
                    Console.Write("Invalid input. Please enter a valid cost: ");
                }

                Console.WriteLine(); // spacing
            }

            // Step 3: Display all cars
            Console.WriteLine("\nCar Details:\n");
            Console.WriteLine("{0,-10} {1,-10} {2,10}", "Make", "Model", "Cost ($)");
            Console.WriteLine("--------------------------------------");

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("{0,-10} {1,-10} {2,10:F2}", carMake[i], carModel[i], carCost[i]);
            }

            // Step 4: Find the most expensive car
            double maxCost = carCost[0];
            int indexOfMax = 0;

            for (int i = 1; i < 5; i++)
            {
                if (carCost[i] > maxCost)
                {
                    maxCost = carCost[i];
                    indexOfMax = i;
                }
            }

            Console.WriteLine("\n--------------------------------------");
            Console.WriteLine($"The most expensive car is: {carMake[indexOfMax]} {carModel[indexOfMax]} - ${maxCost:F2}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

