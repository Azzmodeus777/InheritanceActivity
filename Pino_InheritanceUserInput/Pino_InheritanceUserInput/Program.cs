using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pino_InheritanceUserInput
{
    //Khein Retsel B. Pino 
    //BSIT-301
    //EXER_08: Inheritance with User Input
    class Program
        {
            static void Main(string[] args)
            {
                bool continueChoosing = true; // Flag to control the loop
                while (continueChoosing)
                {
                    // Menu selection for shoe type
                    Console.WriteLine("\nChoose Shoe Type:");
                    Console.WriteLine("1 - Running Shoes");
                    Console.WriteLine("2 - Formal Shoes");
                    Console.WriteLine("3 - Exit");
                    Console.Write("Enter choice: ");

                    int choice;
                    if (int.TryParse(Console.ReadLine(), out choice))
                    {
                        if (choice == 1) // Running Shoes path
                        {
                            Console.Write("Enter Brand: ");
                            string brand = Console.ReadLine();

                            Console.Write("Enter Size: ");
                            double size = Convert.ToDouble(Console.ReadLine());

                            Console.Write("Enter Cushioning Type: ");
                            string cushioning = Console.ReadLine();

                            Console.Write("Enter Traction Level: ");
                            string traction = Console.ReadLine();

                            // Create and show RunningShoes object
                            RunningShoes runShoe = new RunningShoes(brand, size, cushioning, traction);
                            runShoe.DisplayDetails();
                        }
                        else if (choice == 2) // Formal Shoes path
                        {
                            Console.Write("Enter Brand: ");
                            string brand = Console.ReadLine();

                            Console.Write("Enter Size: ");
                            double size = Convert.ToDouble(Console.ReadLine());

                            Console.Write("Enter Material: ");
                            string material = Console.ReadLine();

                            Console.Write("Enter Style: ");
                            string style = Console.ReadLine();

                            // Create and show FormalShoes object
                            FormalShoes formShoe = new FormalShoes(brand, size, material, style);
                            formShoe.DisplayDetails();
                        }
                        else if (choice == 3) // Exit the program
                        {
                            continueChoosing = false; // Set the flag to false to exit the loop
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! Please enter 1 for Running Shoes, 2 for Formal Shoes, or 3 to Exit.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid input! Please enter a valid number.");
                    }
                }

                Console.WriteLine("\nGoodbye!");
                Console.ReadKey();  // Wait before closing program
            }
        }
}
