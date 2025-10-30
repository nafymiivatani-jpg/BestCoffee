using System;

namespace BestCoffee
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] BestCoffeeMenu =
            {
                "Coffee",
                "Latte",
                "Croissant",
                "Cappuccino",
                "Tea"
            };

            double[] CoffeePrice =
            {
                3.75,
                5.95,
                4.63,
                5.50,
                4.50
            };

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Welcome to BestCoffee!");
            Console.ResetColor();

            Console.WriteLine("Press any key to see the cafe menu...");
            Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Cafe Menu:");
            Console.ResetColor();

            for (int i = 0; i < BestCoffeeMenu.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($"{i + 1}. {BestCoffeeMenu[i]} - ");
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write($"{CoffeePrice[i]}");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("$");
                Console.ResetColor();
            }

            Console.Write("\nEnter the number of the item you want to buy (1-5): ");
            int chooseItem = Convert.ToInt32(Console.ReadLine()) - 1;

            Console.Write("Enter quantity: ");
            int quantity = Convert.ToInt32(Console.ReadLine());

            double totalPrice = CoffeePrice[chooseItem] * quantity;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Total Price: " + totalPrice + "$");
            Console.ResetColor();

            Random random = new Random();
            int discount = random.Next(1, 10);
            double finalPrice = totalPrice - (totalPrice * discount / 100);
            finalPrice = Math.Round(finalPrice, 2);

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Congratulations! You got a discount of " + discount + "%");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Final Price after discount: " + finalPrice + "$");
            Console.ResetColor();

            double popularityIndex = Math.Sqrt(quantity * 10);
            popularityIndex = Math.Round(popularityIndex, 2);

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Popularity index: " + popularityIndex);
            Console.ResetColor();

            double taxRate = 0.05;
            double tax = Math.Round(finalPrice * taxRate, 2);
            double finalPriceWithTax = finalPrice + tax;

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Added cafe tax: " + tax + "$");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Final Price (with tax): " + finalPriceWithTax + "$");
            Console.ResetColor();

            Console.WriteLine("\nPress any key to confirm your order...");
            Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Order confirmed!");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nYour order details:");
            Console.ResetColor();
            Console.WriteLine("Item: " + BestCoffeeMenu[chooseItem]);
            Console.WriteLine("Quantity: " + quantity);
            Console.WriteLine("Discount: " + discount + "%");
            Console.WriteLine("Popularity index: " + popularityIndex);
            Console.WriteLine("Tax: " + tax + "$");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Final Price (with tax): " + finalPriceWithTax + "$");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nThank you for visiting BestCoffee!");
            Console.ResetColor();
        }
    }
}
