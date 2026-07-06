using System;
using DateCalculatorApp.Models;
using DateCalculatorApp.Services;

namespace DateCalculatorApp
{
    // Entry point for the Date Calculator application.
    // Handles user input console operations, validations, and display logic.
    internal class Program
    {
        private static void Main(string[] args)
        {
            if (args.Length > 0 && (args[0] == "--test" || args[0] == "-t"))
            {
                bool success = DateCalculatorTests.RunTests();
                Environment.Exit(success ? 0 : 1);
            }

            Console.Title = "Date Calculator App - Manual Date Addition";
            DateCalculatorService dateService = new DateCalculatorService();

            Console.WriteLine("==================================================");
            Console.WriteLine("          Date Calculator Console App            ");
            Console.WriteLine("==================================================");
            Console.WriteLine("This application adds days to a date manually,");
            Console.WriteLine("without using built-in DateTime date manipulation.");
            Console.WriteLine("==================================================\n");

            bool keepRunning = true;
            while (keepRunning)
            {
                try
                {
                    // 1. Read and validate date input
                    Console.Write("Enter start date (dd/MM/yyyy): ");
                    string? dateInput = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(dateInput))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Error: Date input cannot be empty.\n");
                        Console.ResetColor();
                        continue;
                    }

                    CustomDate startDate = dateService.ParseDate(dateInput.Trim());

                    // 2. Read and validate days to add
                    Console.Write("Enter number of days to add: ");
                    string? daysInput = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(daysInput))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Error: Number of days to add cannot be empty.\n");
                        Console.ResetColor();
                        continue;
                    }

                    if (!int.TryParse(daysInput.Trim(), out int daysToAdd))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Error: Days to add must be a valid integer.\n");
                        Console.ResetColor();
                        continue;
                    }

                    if (daysToAdd < 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Error: Days to add must be a non-negative integer.\n");
                        Console.ResetColor();
                        continue;
                    }

                    // 3. Perform manual calculation
                    CustomDate resultDate = dateService.AddDays(startDate, daysToAdd);

                    // 4. Output results
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Calculation Success:");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"  Input Date:  {startDate}");
                    Console.WriteLine($"  Days to Add: {daysToAdd}");
                    Console.WriteLine($"  New Date:    {resultDate}");
                    Console.ResetColor();
                    Console.WriteLine("--------------------------------------------------\n");
                }
                catch (FormatException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Format Error: {ex.Message}\n");
                    Console.ResetColor();
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Validation Error: {ex.Message}\n");
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Unexpected Error: {ex.Message}\n");
                    Console.ResetColor();
                }

                // Ask to run again
                Console.Write("Would you like to calculate another date? (y/n): ");
                string? response = Console.ReadLine()?.Trim().ToLower();
                keepRunning = (response == "y" || response == "yes");
                Console.WriteLine();
            }

            Console.WriteLine("Thank you for using the Date Calculator App. Goodbye!");
        }
    }
}
