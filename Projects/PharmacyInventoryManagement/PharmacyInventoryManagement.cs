using System;
using System.Collections.Generic;
using System.Text;

namespace FirstProject
{
    internal class Pharmacy_Inventory_Management_System
    {
        public static void Run()
        {
            //===================
            //= Welcome Massege =
            //===================
            Console.WriteLine("=============================== Hello, Sir ================================");
            Console.WriteLine("========== Welome To Inventory System Of [ El-Shennawy Pharmacy ],=========");
            Console.WriteLine("= Where Your Journey Toward Better Health And Greater Peace Of Mind Begins=");
            Console.WriteLine("===========================================================================");
            //=================================
            // Enter Number Of Register Product
            //=================================
            Console.Write("How many products do you want to register ? : ");
            bool isValid = int.TryParse(Console.ReadLine(), out int registerProducts);
            //===========================
            // Validate Register Products
            //===========================
            while (!isValid || registerProducts <= 0)
            {
                if (!isValid)
                {
                    Console.WriteLine("InPut Not Converted Please Try Again!");
                    Console.Write("Please Enter Positive Number : ");
                }
                else if (registerProducts <= 0)
                {
                    Console.WriteLine("InPut Not Valid Number Please Try Again!");
                    Console.Write("Please Enter Positive Number : ");
                }

                isValid = int.TryParse(Console.ReadLine(), out registerProducts);
            }
            Console.WriteLine("\n");

            //====================
            // Define Product Name
            //====================
            string[] productName = new string[registerProducts];
            Console.WriteLine("======================== Register Name Of Products ========================");

            for (int i = 0; i < productName.Length; i++)
            {
                Console.Write($"Please Enter Name Of Product Number {i + 1} : ");
                productName[i] = Console.ReadLine();

                //======================
                // Validate Product Name
                //======================
                while (string.IsNullOrWhiteSpace(productName[i]))
                //مهمه جدا ال [registerProducts - 1]
                //علشان ميطلعش ال [System.IndexOutOfRangeException: 'Index was outside the bounds of the array]
                {
                    Console.Write("Product Name Not Valid, Please Try Again!");
                    Console.Write($"Please Enter Name Of Product Number {i + 1} : ");
                    productName[i] = Console.ReadLine();
                }
            }
            Console.WriteLine("\n");



            //=====================
            // Define Product Price
            //=====================
            int[] productPrice = new int[registerProducts];
            Console.WriteLine("======================= Register  Price Of Products =======================");

            for (int i = 0; i < productPrice.Length; i++)
            {
                Console.Write($"Please Enter Price Of {productName[i]} : ");
                isValid = int.TryParse(Console.ReadLine(), out productPrice[i]);

                //=======================
                // Validate Product Price
                //=======================
                while (!isValid || productPrice[i] <= 0)
                {
                    if (!isValid)
                    {
                        Console.WriteLine($"InPut Not Converted Please Try Again!");
                        Console.Write($"Please Enter Price Of {productName[i]} : ");
                    }
                    else if (productPrice[i] <= 0)
                    {
                        Console.WriteLine($"InPut {productPrice[i]} Not Valid Number Please Try Again!");
                        Console.Write($"Please Enter Price Of {productName[i]} : ");
                    }
                    isValid = int.TryParse(Console.ReadLine(), out productPrice[i]);
                }
            }
            Console.WriteLine("\n");


            //=====================
            // Define Product Stock
            //=====================
            int[] productStock = new int[registerProducts];
            Console.WriteLine("======================= Register  Stock Of Products =======================");
            for (int i = 0; i < productStock.Length; i++)
            {
                Console.Write($"Please Enter Stock Of Product {productName[i]} : ");
                isValid = int.TryParse(Console.ReadLine(), out productStock[i]);

                //=======================
                // Validate Product Stock
                //=======================
                while (!isValid || productStock[i] < 0)
                {
                    if (!isValid)
                    {
                        Console.WriteLine($"InPut Not Converted Please Try Again!");
                        Console.Write($"Please Enter Stock Of {productName[i]} : ");
                    }
                    else if (productStock[i] < 0)
                    {
                        Console.WriteLine($"InPut {productStock[i]} Not Valid Number Please Try Again!");
                        Console.Write($"Please Enter Stock Of {productName[i]} : ");
                    }
                    isValid = int.TryParse(Console.ReadLine(), out productStock[i]);
                }
            }
            //================================
            // Massege For Regitered Successed
            //================================
            Console.WriteLine("\n");
            Console.WriteLine("All Products Registered Successfully!");


        }
    }
}
