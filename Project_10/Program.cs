using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("Enter the number of the tool you want:\n1: Regular Calculator\n2: Geometry Areas\n3: Trigonometry (sin, cos, tan)\n0: Exit");

                int choice;
                bool success = int.TryParse(Console.ReadLine(), out choice);

                if (success == false)
                {
                    Console.WriteLine("Please enter a valid number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter the required calculation you want to do:\n1. Addition\n2. Subtraction\n3. Multiplication\n4. Division\n0. Back to Main Menu");
                        int op;
                        if (!int.TryParse(Console.ReadLine(), out op))
                        {
                            Console.WriteLine("Invalid input! Please enter a number.");
                            break;
                        }

                        if (op == 0)
                        {
                            break;
                        }

                        Console.Write("Enter number 1: ");
                        double num1;
                        if (!double.TryParse(Console.ReadLine(), out num1))
                        {
                            Console.WriteLine("Invalid input! Please enter a valid number.");
                            break;
                        }

                        Console.Write("Enter number 2: ");
                        double num2;
                        if (!double.TryParse(Console.ReadLine(), out num2))
                        {
                            Console.WriteLine("Invalid input! Please enter a valid number.");
                            break;
                        }

                        switch (op)
                        {
                            case 1:
                                Console.WriteLine("Result = " + (num1 + num2));
                                break;
                            case 2:
                                Console.WriteLine("Result = " + (num1 - num2));
                                break;
                            case 3:
                                Console.WriteLine("Result = " + (num1 * num2));
                                break;
                            case 4:
                                if (num2 == 0)
                                {
                                    Console.WriteLine("Cannot divide by zero!");
                                }
                                else
                                {
                                    Console.WriteLine("Result = " + (num1 / num2));
                                }
                                break;
                            default:
                                Console.WriteLine("Invalid choice.");
                                break;
                        }

                        break;

                    case 2:
                        Console.WriteLine("Enter the area formula you want to use:\n1. Area of Circle\n2. Area of Triangle\n3. Area of Square\n4. Area of Rectangle\n5. Surface Area of Cylinder\n0. Back to Main Menu");

                        int shape;
                        if (!int.TryParse(Console.ReadLine(), out shape))
                        {
                            Console.WriteLine("Invalid input! Please enter a number.");
                            break;
                        }

                        if (shape == 0)
                        {
                            break;
                        }

                        switch (shape)
                        {
                            case 1:
                                Console.Write("Enter radius: ");
                                double r;
                                if (!double.TryParse(Console.ReadLine(), out r) || r <= 0)
                                {
                                    Console.WriteLine("Invalid input! Radius must be greater than 0.");
                                    break;
                                }
                                Console.WriteLine("Area of Circle = " + (Math.PI * r * r));
                                break;

                            case 2:
                                Console.Write("Enter base: ");
                                double b;
                                if (!double.TryParse(Console.ReadLine(), out b) || b <= 0)
                                {
                                    Console.WriteLine("Invalid input! Base must be greater than 0.");
                                    break;
                                }
                                Console.Write("Enter height: ");
                                double h;
                                if (!double.TryParse(Console.ReadLine(), out h) || h <= 0)
                                {
                                    Console.WriteLine("Invalid input! Height must be greater than 0.");
                                    break;
                                }
                                Console.WriteLine("Area of Triangle = " + (0.5 * b * h));
                                break;

                            case 3:
                                Console.Write("Enter side length: ");
                                double side;
                                if (!double.TryParse(Console.ReadLine(), out side) || side <= 0)
                                {
                                    Console.WriteLine("Invalid input! Side must be greater than 0.");
                                    break;
                                }
                                Console.WriteLine("Area of Square = " + (side * side));
                                break;

                            case 4:
                                Console.Write("Enter length: ");
                                double length;
                                if (!double.TryParse(Console.ReadLine(), out length) || length <= 0)
                                {
                                    Console.WriteLine("Invalid input! Length must be greater than 0.");
                                    break;
                                }
                                Console.Write("Enter width: ");
                                double width;
                                if (!double.TryParse(Console.ReadLine(), out width) || width <= 0)
                                {
                                    Console.WriteLine("Invalid input! Width must be greater than 0.");
                                    break;
                                }
                                Console.WriteLine("Area of Rectangle = " + (length * width));
                                break;

                            case 5:
                                Console.Write("Enter radius: ");
                                double cr;
                                if (!double.TryParse(Console.ReadLine(), out cr) || cr <= 0)
                                {
                                    Console.WriteLine("Invalid input! Radius must be greater than 0.");
                                    break;
                                }
                                Console.Write("Enter height: ");
                                double ch;
                                if (!double.TryParse(Console.ReadLine(), out ch) || ch <= 0)
                                {
                                    Console.WriteLine("Invalid input! Height must be greater than 0.");
                                    break;
                                }
                                Console.WriteLine("Surface Area of Cylinder = " + (2 * Math.PI * cr * (cr + ch)));
                                break;

                            default:
                                Console.WriteLine("Invalid choice.");
                                break;
                        }

                        break;

                    case 3:
                        Console.WriteLine("Enter the formula you want to calculate:\n1. sin\n2. cos\n3. tan\n0. Back to Main Menu");

                        int trigChoice;
                        if (!int.TryParse(Console.ReadLine(), out trigChoice))
                        {
                            Console.WriteLine("Invalid input! Please enter a number.");
                            break;
                        }

                        if (trigChoice == 0)
                        {
                            break;
                        }

                        Console.Write("Enter the angle in degrees: ");
                        double angle;
                        if (!double.TryParse(Console.ReadLine(), out angle))
                        {
                            Console.WriteLine("Invalid input! Please enter a valid number.");
                            break;
                        }

                        double radians = angle * Math.PI / 180;

                        switch (trigChoice)
                        {
                            case 1:
                                Console.WriteLine($"sin({angle}) = {Math.Sin(radians):F4}");
                                break;

                            case 2:
                                Console.WriteLine($"cos({angle}) = {Math.Cos(radians):F4}");
                                break;

                            case 3:
                                if (Math.Abs(Math.Cos(radians)) < 0.000001)
                                {
                                    Console.WriteLine("Undefined");
                                }
                                else
                                {
                                    Console.WriteLine($"tan({angle}) = {Math.Tan(radians):F4}");
                                }
                                break;

                            default:
                                Console.WriteLine("Invalid choice.");
                                break;
                        }

                        break;

                    case 0:
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Please choose a number from 0 to 3.");
                        break;
                }
            }
        }
    }
}
