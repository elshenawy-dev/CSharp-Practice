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
            decimal[] productPrice = new decimal[registerProducts];
            Console.WriteLine("======================= Register  Price Of Products =======================");

            for (int i = 0; i < productPrice.Length; i++)
            {
                Console.Write($"Please Enter Price Of {productName[i]} : ");
                isValid = decimal.TryParse(Console.ReadLine(), out productPrice[i]);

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
                    isValid = decimal.TryParse(Console.ReadLine(), out productPrice[i]);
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
            Console.WriteLine("\n");

            Console.Clear();



            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("===========================================================================");
                Console.WriteLine("================================ Main Menu ================================");
                Console.WriteLine("===========================================================================");
                Console.WriteLine("\n");
                Console.WriteLine("                       PHARMACY INVENTORY SYSTEM                           ");
                Console.WriteLine("===========================================================================");
                Console.WriteLine(
                    $" 1 - Display All Products \n" +
                    $" 2 - Display Product In Reverse \n" +
                    $" 3 - Search For A Product \n" +
                    $" 4 - Display Total Inventory Value \n" +
                    $" 5 - Display Total Stock Quantity\n" +
                    $" 6 - Find Product With Highest Price\n" +
                    $" 7 - Find Product With Lowest Price\n" +
                    $" 8 - Display Products With Low Stock\n" +
                    $" 9 - Update Product Stock\n" +
                    $" 10- Exit");
                Console.WriteLine("===========================================================================");

                Console.WriteLine("\n");

                Console.Write("Please Enter Number Between [ 1 : 10 ] : ");
                isValid = int.TryParse(Console.ReadLine(), out int mainDepartment);
                while (!isValid || mainDepartment <= 0 || mainDepartment > 10)
                {
                    if (!isValid)
                    {
                        Console.WriteLine("InPut Not Converted Please Try Again!");
                        Console.Write("Please Enter Number Between [ 1 : 10 ] : ");
                    }
                    else if (mainDepartment <= 0)
                    {
                        Console.WriteLine("InPut Out Of Range Please Try Again!");
                        Console.Write("Please Enter Number Between [ 1 : 10 ] : ");
                    }

                    isValid = int.TryParse(Console.ReadLine(), out mainDepartment);
                }
                Console.WriteLine("\n");

                switch (mainDepartment)
                {
                    case 1:
                        bool isDisplayingProducts = true;
                        while (isDisplayingProducts)
                        {
                            Console.Clear();
                            Console.WriteLine("======================= Display All Products =============================");
                            Console.WriteLine("\n");

                            for (int i = 0; i < productName.Length; i++)
                            {
                                Console.WriteLine($" Product Name : {productName[i],2}");
                                Console.WriteLine($" Product Price: {productPrice[i],2} EGP");
                                Console.WriteLine($" Product Stock: {productStock[i],2}");
                                Console.WriteLine("\n");
                            }
                            Console.Write("Press 0 To Return To Main Menu: ");
                            int choice;

                            while (!int.TryParse(Console.ReadLine(), out choice) || choice != 0)
                            {
                                Console.WriteLine("Invalid Input! Please Enter 0.");
                            }
                            isDisplayingProducts = false;
                        }
                        break;
                    case 2:
                        bool isDisplayingReverseProduct = true;
                        while (isDisplayingReverseProduct)
                        {
                            Console.Clear();
                            Console.WriteLine("===================== Display Reverse Products ===========================");
                            Console.WriteLine("\n");
                            for (int i = registerProducts - 1; i >= 0; i--)
                            {
                                Console.WriteLine($" Product Name : {productName[i],2}");
                                Console.WriteLine($" Product Price: {productPrice[i],2} EGP");
                                Console.WriteLine($" Product Stock: {productStock[i],2}");
                                Console.WriteLine("\n");
                            }
                            Console.Write("Press 0 To Return To Main Menu: ");
                            int choiceOfRverse;

                            while (!int.TryParse(Console.ReadLine(), out choiceOfRverse) || choiceOfRverse != 0)
                            {
                                Console.WriteLine("Invalid Input! Please Enter 0.");
                            }
                            isDisplayingReverseProduct = false;

                        }
                        break;
                    case 10:
                        Console.WriteLine("Thank You For Using Our PHARMACY INVENTORY SYSTEM ");
                        Console.WriteLine("We Wish You Continued Health And Well-Being");
                        isRunning = false;
                        break;

                }



            }
        }
    }
}

