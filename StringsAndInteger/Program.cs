// See https://aka.ms/new-console-template for more information


using System;
using System.Collections.Generic;
class Program
{
    static void Main()
    {
        //A list of integers 
        List<int> values = new List<int>() { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };

        Console.WriteLine("Input a number to divide the list of integers!");


        while (true)

        {   // Get user input and convert to integer
            string userInput = Console.ReadLine();
            // Validate input
            bool validInput = float.TryParse(userInput, out float input);
            // If input is valid, proceed with division
            if (validInput)
            {
            
                try
                {
                    //check if input is zero
                    if (input == 0)
                        //throw exception
                        throw new DivideByZeroException();

                    // Loop through the list and divide each number by user input
                    for (int i = 0; i < values.Count; i++)
                    {
                        // Print the result to the console
                        Console.WriteLine($"The number {values[i]} divided by {input} = {values[i] / input}");

                    }
                    // Exit the loop if successful
                    break;
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine("Please don't divide by zero.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    Console.WriteLine("The program has emerged from the try/catch block and continued on with program execution.");
                }

            }
            else
            {
                Console.WriteLine("Please type in a valid number.");
            }

        }
    }
}