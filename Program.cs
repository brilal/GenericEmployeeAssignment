// This file contains the Main method where the program starts.
// It creates two Employee objects using different generic types (string and int).
// It assigns lists to their Things property and prints all values to the Console.

using System;
using System.Collections.Generic;

namespace GenericEmployeeAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // Instantiate an Employee object using <string> as the generic type
            Employee<string> employeeString = new Employee<string>();
            employeeString.FirstName = "John";          // Assign first name
            employeeString.LastName = "Smith";          // Assign last name

            // Assign a list of strings to the Things property
            employeeString.Things = new List<string>()
            {
                "Laptop",
                "Notebook",
                "Pen"
            };

            // Instantiate an Employee object using <int> as the generic type
            Employee<int> employeeInt = new Employee<int>();
            employeeInt.FirstName = "Jane";             // Assign first name
            employeeInt.LastName = "Doe";               // Assign last name

            // Assign a list of integers to the Things property
            employeeInt.Things = new List<int>()
            {
                10,
                20,
                30
            };

            // Print all string Things for employeeString
            Console.WriteLine("Employee<string> Things:");
            foreach (string item in employeeString.Things)
            {
                // Print each item in the list
                Console.WriteLine(item);
            }

            Console.WriteLine(); // Blank line for readability

            // Print all integer Things for employeeInt
            Console.WriteLine("Employee<int> Things:");
            foreach (int number in employeeInt.Things)
            {
                // Print each number in the list
                Console.WriteLine(number);
            }

            // Pause the console so the user can read the output
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
