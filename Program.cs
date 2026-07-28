using System;
using System.Collections.Generic;

namespace SydneyCoffee
{
    public class Customer
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public string ResellerStatus { get; set; }
        public double TotalCharge { get; set; }

        public Customer()
        {
            Name = "";
            Quantity = 0;
            ResellerStatus = "no";
            TotalCharge = 0;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // CHANGE 2: Using List instead of fixed array
            List<Customer> customers = new List<Customer>();

            double min = 9999999;
            String minName = "";
            double max = -1;
            String maxName = "";

            bool continueAdding = true;
            int customerCount = 0;
 Console.WriteLine("\t\t\t\tWelcome to use Sydney Coffee Program");
            Console.WriteLine("\t\t\t\tDeveloped by saurab260");  // ← CHANGE 1
            Console.WriteLine();                                  // ← CHANGE 1
            while (continueAdding)
            {
                customerCount++;
                Console.WriteLine($"\n--- Customer {customerCount} ---");

                Customer customer = new Customer();

                Console.Write("Enter customer name: ");
                customer.Name = Console.ReadLine();

                // CHANGE 4: Using validated input method for quantity
                customer.Quantity = GetValidIntegerInput(
                    "Enter the number of coffee beans bags (bag/1kg): ",
                    1,
                    200
                );

                // CHANGE 3: Using extracted method for price calculation
                double pricePerBag = CalculatePricePerBag(customer.Quantity);
                double totalPrice = pricePerBag * customer.Quantity;

                // CHANGE 4: Using validated input method for reseller status
                customer.ResellerStatus = GetValidResellerStatus();

                if (customer.ResellerStatus == "yes")
                {
                    customer.TotalCharge = totalPrice * 0.8;
                }
                else
                {
                    customer.TotalCharge = totalPrice;
                }

                Console.WriteLine(String.Format("The total sales value from {0} is ${1}", customer.Name, customer.TotalCharge));
                Console.WriteLine("-----------------------------------------------------------------------------");

                if (min > customer.TotalCharge)
                {
                    min = customer.TotalCharge;
                    minName = customer.Name;
                }

                if (max < customer.TotalCharge)
                {
                    max = customer.TotalCharge;
                    maxName = customer.Name;
                }

                // CHANGE 2: Adding customer to List
                customers.Add(customer);

                Console.Write("\nDo you want to add another customer? (yes/no): ");
                string response = Console.ReadLine()?.ToLower().Trim();
                if (response != "yes")
                {
                    continueAdding = false;
                }
            }

            Console.WriteLine("\n\t\t\t\t\tSummary of sales\n");
            Console.WriteLine("-----------------------------------------------------------------------------");
            Console.WriteLine("-----------------------------------------------------------------------------");

            // Display table header
            Console.WriteLine(String.Format("{0,15}{1,10}{2,10}{3,10}",
                        "Name", "Quantity", "Reseller", "Charge"));

            // CHANGE 2: Using foreach loop to display all customers
            foreach (Customer customer in customers)
            {
                Console.WriteLine(String.Format("{0,15}{1,10}{2,10}{3,10}",
                       customer.Name,
                       customer.Quantity,
                       customer.ResellerStatus,
                       customer.TotalCharge));
            }

            Console.WriteLine("-----------------------------------------------------------------------------");
            Console.WriteLine("-----------------------------------------------------------------------------");
            Console.WriteLine(String.Format("The customer spending most is {0} ${1}", maxName, max));
            Console.WriteLine(String.Format("The customer spending least is {0} ${1}", minName, min));

            // CHANGE 2: Display total number of customers
            Console.WriteLine($"\nTotal number of customers processed: {customers.Count}");

             Console.WriteLine("\nThank you for using Sydney Coffee Program!");  // ← CHANGE 2
            Console.WriteLine("Have a great day!");                            // ← CHANGE 2
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // CHANGE 3: Extracted method for price calculation
        static double CalculatePricePerBag(int quantity)
        {
            if (quantity <= 5)
            {
                return 36.0;
            }
            else if (quantity <= 15)
            {
                return 34.5;
            }
            else
            {
                return 32.7;
            }
        }

        // CHANGE 4: Extracted method for integer input validation
        static int GetValidIntegerInput(string prompt, int min, int max)
        {
            int result;
            bool isValid = false;

            do
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out result))
                {
                    if (result >= min && result <= max)
                    {
                        isValid = true;
                    }
                    else
                    {
                        Console.WriteLine($"Invalid Input! Value must be between {min} and {max}.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid Input! Please enter a valid number.");
                }
            } while (!isValid);

            return result;
        }

        // CHANGE 4: Extracted method for reseller status validation
        static string GetValidResellerStatus()
        {
            string input;
            bool isValid = false;

            do
            {
                Console.Write("Enter yes/no to indicate whether you are a reseller: ");
                input = Console.ReadLine()?.ToLower().Trim();

                if (input == "yes" || input == "no")
                {
                    isValid = true;
                }
                else
                {
                    Console.WriteLine("Invalid input! Please enter 'yes' or 'no'.");
                }
            } while (!isValid);

            return input;
        }
    }
}