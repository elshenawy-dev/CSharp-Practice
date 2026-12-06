using System;
using System.Collections.Generic;
using System.Text;

namespace FirstProject.Array_Practice
{
    internal class ArrayPractice
    {
        public static void Run()
        {

            
        }




        

        public static void Pharmacy_Product_SearchAndSales()
        {
            string[] products = { "panadol", "augmentin", "doliprane", "cataflam", "xithrone" };
            int[] price = { 25, 80, 35, 45, 120 };




            Console.WriteLine("Please Enter Product You Want ");
            string productName = Console.ReadLine();
            bool isChecked = false;
            int i = 0;

            for (; i < products.Length; i++)
            {
                if (productName.ToUpper() == products[i].ToUpper())
                {
                    isChecked = true;
                    break;
                }

            }
            if (isChecked)
            {
                Console.WriteLine("Product Found");
                Console.WriteLine($"Product Name = {products[i]}");
                Console.WriteLine($"Product Price = {price[i]}");

                // Enter quantity
                Console.Write("Please Enter Quantity: ");
                int quantity = 0;

                while (!int.TryParse(Console.ReadLine(), out quantity) || quantity <= 0)
                {
                    Console.WriteLine("Not Valid Number! Try Again");

                    Console.Write("Please Enter Quantity: ");

                }

                // Calculate total price
                int totalPrice = price[i] * quantity;

                // Print receipt
                Console.WriteLine("\n======= Receipt =======");
                Console.WriteLine($"Product Name: {products[i]}");
                Console.WriteLine($"Unit Price: {price[i]}");
                Console.WriteLine($"Quantity: {quantity}");
                Console.WriteLine($"Total Price: {totalPrice}");

            }
            else
            {
                Console.WriteLine("Product Not Found");
            }

        }

        public static void Pharmacy_Inventory_Analyzer()
        {

            string[] products = { "Augmentin", "Panadol", "Cataflam", "Doliprane", "Adol", "Zyrtic", "Claritin", "Telfast" };
            int[] stock = { 55, 60, 30, 1, 3, 44, 2, 35 };

            Console.WriteLine("======= Pharmacy Inventory Report =======\n\n");
            int totalStock = 0;

            for (int i = 0; i < products.Length; i++)
            {
                Console.WriteLine($"{products[i],-10}   : {stock[i],2}");
                totalStock += stock[i];
            }
            Console.WriteLine("\n");

            Console.WriteLine($"Total Stock = {totalStock}");

            int max = stock[0];
            int min = stock[0];
            string maxProduct = "";
            string minProduct = "";

            for (int i = 0; i < stock.Length; i++)
            {
                if (stock[i] > max)
                {
                    max = stock[i];
                    maxProduct = products[i];

                }

                if (stock[i] < min)
                {
                    min = stock[i];
                    minProduct = products[i];


                }
            }

            Console.WriteLine("\n");
            Console.WriteLine($"Highest Stock : {maxProduct,-2}=>{max,1}");
            Console.WriteLine($"Lowest Stock  : {minProduct,-2}=>{min,1}");
            Console.WriteLine("\n");


            int lowStockCount = 0;

            for (int i = 0; i < stock.Length; i++)
            {
                if (stock[i] < 5)
                {
                    lowStockCount++;
                }

            }

            int[] lowest = new int[lowStockCount];
            string[] lowestProducts = new string[lowStockCount];
            int j = 0;
            for (int i = 0; i < stock.Length; i++)
            {
                if (stock[i] < 5)
                {
                    lowest[j] = stock[i];
                    lowestProducts[j] = products[i];
                    j++;
                }
            }


            if (lowest.Length == 0)
            {
                Console.WriteLine("No Low Stock Products Found.");
            }
            else
            {
                Console.WriteLine("Low Stock Products:");

                for (int i = 0; i < lowest.Length; i++)
                {
                    Console.WriteLine($"{lowestProducts[i],-15}: {lowest[i],5}");
                }
            }
        }
    }
}
