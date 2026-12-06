using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace FirstProject.Loop
{
    internal class While_Loop
    {

        public static void Run()
        {

        }


        public static void Practice_1()
        {
            int stock = 5;
            while (stock >= 0)
            {
                Console.WriteLine($"Remaining Stock: {stock}");
                stock--;
            }
            Console.WriteLine("Stock Fineshed!");
        }
        public static void Quantity_Validation()
        {
            Console.WriteLine("******* Welcome To Pharmacy ******\n\n\n\n");
            Console.WriteLine(" Plese Enter Quantity ");
            int quantity = 0;
            bool quantityCheck = int.TryParse(Console.ReadLine(), out quantity);

            while (!quantityCheck || quantity <= 0)
            {

                Console.WriteLine("Number Not Valid! Please Enter Numer Again. ");
                quantityCheck = int.TryParse(Console.ReadLine(), out quantity);
            }

            Console.WriteLine(" Login Accepted. ");
        }
        public static void Pharmacy_Stock_Management()
        {
            int stock = 10;
            int purchase = 0;


            Console.WriteLine($"Avilable Stock : {stock} ");
            Console.WriteLine(" Please Enter Purches Quantity : ");

            bool purchaseCheck = int.TryParse(Console.ReadLine(), out purchase);



            while (!purchaseCheck || purchase > stock || purchase <= 0)
            {
                if (!purchaseCheck)
                {
                    Console.WriteLine("Not Valid Input!");

                }
                else
                {
                    Console.WriteLine("Not Enough Stock! Try Again.");
                }
                purchaseCheck = int.TryParse(Console.ReadLine(), out purchase);
            }

            stock -= purchase;
            Console.WriteLine("Purchase Successful! ");

            Console.WriteLine($"Remaining Stock:{stock} ");

        }
        public static void Daily_Sales_Counter_By_While()
        {
            Console.WriteLine(" Please Enter Sale Amount : ");
            decimal dailySales = 0;
            decimal totalSales = 0;
            decimal.TryParse(Console.ReadLine(), out dailySales);

            while (dailySales != 0)
            {
                totalSales += dailySales;
                Console.WriteLine(" Please Enter Sale Amount : ");
                decimal.TryParse(Console.ReadLine(), out dailySales);
            }

            Console.WriteLine($" Total Sales: {totalSales} ");
        }
        public static void Pharmacy_Menu_System()
        {
            Console.WriteLine("======= Pharmacy System =======\n\n");


            int choise = 0;



            decimal totalSale = 0;





            while (choise != 3)
            {
                Console.WriteLine("1. Add New Sale\r\n" +
                                  "2. View Total Sales\r\n" +
                                  "3. Exit\n\n");
                Console.WriteLine("Choose Your Option : ");
                bool isConverted =
                    int.TryParse(Console.ReadLine(), out choise);

                while (!isConverted)
                {
                    Console.WriteLine("Error ! Try Again.");
                    isConverted = int.TryParse(Console.ReadLine(), out choise);
                }


                switch (choise)
                {
                    case 1:

                        Console.WriteLine("Add New Sale");
                        Console.Write("Enter Sale Amount (0 to finish): ");
                        decimal.TryParse(Console.ReadLine(), out decimal addNewSale);


                        while (addNewSale != 0)
                        {
                            totalSale += addNewSale;
                            Console.WriteLine("Add Successed");

                            Console.WriteLine("Enter Another Sale (0 to finish): ");
                            decimal.TryParse(Console.ReadLine(), out addNewSale);
                        }



                        break;
                    case 2:
                        Console.WriteLine("View Total Sales\n");

                        Console.WriteLine($"Total Sales = {totalSale}");


                        break;
                    case 3:
                        Console.WriteLine("GOOD BYE");


                        break;
                    default:
                        Console.WriteLine("Not Valid Option ! Try Again.");
                        break;

                }
            }
        }
        public static void GuessNumber()
        {
            const int Num = 7;
            int guessNumber = 0;

            do
            {
                Console.WriteLine(" Please Guess The Number : ");
                guessNumber = Convert.ToInt32(Console.ReadLine());
                if (guessNumber != Num)
                {
                    Console.WriteLine("Wrong! Try Again.");
                }
                else
                {
                    Console.WriteLine("Successed");

                }

            } while (guessNumber != Num);
        }
        public static void Factorial()
        {

            Console.WriteLine(" Please Enter Positive Number ");

            int positiveNumber = Convert.ToInt32(Console.ReadLine());
            int fact = 1;

            for (int i = 1; i <= positiveNumber; i++)
            {
                fact *= i;
            }

            Console.WriteLine($" Factorial = {fact}");
        }
        public static void Sum_Numbers()
        {
            Console.WriteLine(" Please Enter Positive Number ");

            int positiveNumber = Convert.ToInt32(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= positiveNumber; i++)
            {
                sum += i;
            }

            Console.WriteLine(sum);

        }
        public static void Daily_Sales_Counter_By_Do_While()
        {
            Console.WriteLine(" Please Enter Sale Amount : ");
            decimal dailySales = 0;
            decimal totalSales = 0;
            decimal.TryParse(Console.ReadLine(), out dailySales);

            do
            {
                totalSales += dailySales;
                Console.WriteLine(" Please Enter Sale Amount : ");
                decimal.TryParse(Console.ReadLine(), out dailySales);
            }
            while (dailySales != 0);

            Console.WriteLine($" Total Sales: {totalSales} ");
        }
        public static void NestedLoop()
        {
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
        public static void Count()
        {
            int number = Convert.ToInt32(Console.ReadLine());

            int count = 0;

            do
            {

                number = (number / 10);
                count++;
            }
            while (number != 0);
            Console.WriteLine($"The Count Of Number = {count}");
        }
        public static void Reversed_Number()
        {
            int number = 56789;
            int reversed = 0;
            int digit = 0;

            do
            {
                digit = number % 10;
                Console.WriteLine(digit);
                number = number / 10;
                reversed = reversed * 10 + digit;

            } while (number != 0);

            Console.WriteLine(reversed);

        }
        public static void FuzzBuzzPlay()
        {

            Console.WriteLine("Please Enter Number [ 1- 30 ]");

            int number = Convert.ToInt32(Console.ReadLine());


            for (int i = 1; i <= number; i++)
            {
                if (i % 3 == 0 && i % 5 == 0)
                    Console.WriteLine("Fizz Buzz");
                else if (i % 5 == 0)
                    Console.WriteLine("Buzz");
                else if (i % 3 == 0)
                    Console.WriteLine("Fizz");
                else
                    Console.WriteLine(i);

            }
        }
        public static void MaximumNumber()
        {
            // Optimized
            int number;
            Console.WriteLine(" Enter Number 1: ");

            int maxNumber = Convert.ToInt32(Console.ReadLine());

            for (int i = 2; i <= 10; i++)
            {
                Console.WriteLine($" Enter Number {i}: ");
                number = Convert.ToInt32(Console.ReadLine());

                if (number > maxNumber)
                    maxNumber = number;
            }
            Console.WriteLine($" Maximum Number is {maxNumber}: ");



            //int number ;
            //int maxNumber = Convert.ToInt32(Console.ReadLine()); ;

            //for (int i = 1; i <= 10; i++)
            //{
            //    Console.WriteLine($" Enter Number {i}: ");
            //    number = Convert.ToInt32(Console.ReadLine());

            //    if (number > maxNumber)
            //        maxNumber = number;
            //}
            //Console.WriteLine($" Maximum Number is {maxNumber}: ");
        }
        public static void Pharmacy_Stock_Analyzer()
        {
            Console.WriteLine("============================================");
            Console.WriteLine("================ Hello, Sir ================");
            Console.WriteLine("== Welcome To Our Pharmacy Stock Analyzer ==");
            Console.WriteLine("============================================");
            Console.WriteLine("Please Enter Any Key To Start ");
            Console.ReadKey();


            Console.WriteLine("Please Enter The Quantity Of Products You Need : ");

            int numberOfProduct = 0;
            bool IsChecked = int.TryParse(Console.ReadLine(), out numberOfProduct);



            string productName = "";
            int stock;
            int soldQuantity = 0;
            int totalSales = 0;
            int maxSoldQuantity = 0;
            string bestSellingProduct = "";
            int minSoldQuantity = 1;
            string lowestSellingProduct = "";






            while (numberOfProduct <= 0 || !IsChecked)
            {
                Console.WriteLine(" Not Valid Number !  Please Try Again.");
                IsChecked = int.TryParse(Console.ReadLine(), out numberOfProduct);

            }



            for (int i = 1; i <= numberOfProduct; i++)
            {
                // NAME 

                Console.WriteLine($"Enter Name Of Product Number {i}: ");
                productName = Console.ReadLine();
                while (String.IsNullOrWhiteSpace(productName))
                {
                    Console.WriteLine("Not Valid Name! Please Try Again");
                    productName = Console.ReadLine();
                }

                // STOCK
                Console.WriteLine("Enter Stock: ");
                IsChecked = int.TryParse(Console.ReadLine(), out stock);

                while (!IsChecked || stock < 0)
                {

                    if (!IsChecked)
                    {
                        Console.WriteLine("Converted Not Successed! Please Try Again");
                    }
                    else
                    {
                        Console.WriteLine(" Oops Number Is Negative! Please Enter Valid Number ");

                    }
                    IsChecked = int.TryParse(Console.ReadLine(), out stock);
                }

                if (stock < 5)
                {
                    Console.WriteLine("Report! Stock Is Low!");
                    Console.WriteLine($"Product Name: {productName}");
                    Console.WriteLine($"Current Stock: {stock}");
                }
                // SOLD QUANTITY
                Console.WriteLine("Enter Sold Quantity: ");
                IsChecked = int.TryParse(Console.ReadLine(), out soldQuantity);

                while (!IsChecked || soldQuantity < 0 || soldQuantity > stock)
                {
                    if (!IsChecked)
                    {
                        Console.WriteLine("Converted Not Successed! Please Try Again");
                    }
                    else if (soldQuantity > stock)
                    {
                        Console.WriteLine("Sale Not Valid! Sold Quantity More Than Stock");
                    }
                    else if (soldQuantity < 0)
                    {
                        Console.WriteLine(" Oops Number Is Negative! Please Enter Valid Number ");

                    }


                    IsChecked = int.TryParse(Console.ReadLine(), out soldQuantity);
                }
                Console.WriteLine("============================================");
                totalSales += soldQuantity;







                // OLD
                //if (soldQuantity > maxSoldQuantity)
                //{
                //    maxSoldQuantity = soldQuantity;
                //    bestSellingProduct = productName;
                //}
                //if (i == 1)
                //{
                //    minSoldQuantity = soldQuantity;
                //    lowestSellingProduct = productName;
                //}
                //else if (soldQuantity < minSoldQuantity)
                //{
                //    minSoldQuantity = soldQuantity;
                //    lowestSellingProduct = productName;
                //}


                // OPTIMIZED 
                if (i == 1 || soldQuantity > maxSoldQuantity)
                {
                    maxSoldQuantity = soldQuantity;
                    bestSellingProduct = productName;
                }
                if (i == 1 || soldQuantity < minSoldQuantity)
                {
                    minSoldQuantity = soldQuantity;
                    lowestSellingProduct = productName;
                }



            }
            Console.WriteLine("============================================");
            Console.WriteLine($"=> Total Sales Quantity = {totalSales} ");
            Console.WriteLine("============================================");
            Console.WriteLine($"Best Selling Product: {bestSellingProduct}");
            Console.WriteLine($"Sold Quantity:{maxSoldQuantity}");
            Console.WriteLine("============================================");
            Console.WriteLine($"Lowest Selling Product: {lowestSellingProduct}");
            Console.WriteLine($"Sold Quantity:{minSoldQuantity}");
            Console.WriteLine("============================================");
        }
        public static void Updated_Pharmacy_Stock_Analyzer()
        {


            Console.WriteLine("============================================");
            Console.WriteLine("================ Hello, Sir ================");
            Console.WriteLine("== Welcome To Our Pharmacy Stock Analyzer ==");
            Console.WriteLine("============================================");
            Console.WriteLine("Please Enter Any Key To Start ");
            Console.ReadKey();

            Console.WriteLine("Please Enter The Quantity Of Products You Need : ");

            int numberOfProduct = 0;
            bool IsChecked = int.TryParse(Console.ReadLine(), out numberOfProduct);

            string productName = "";
            int stock;
            int soldQuantity = 0;
            int totalSales = 0;
            int maxSoldQuantity = 0;
            string bestSellingProduct = "";
            int minSoldQuantity = 1;
            string lowestSellingProduct = "";

            // NEW VARIABLES
            int productCounter = 0;
            string addMore = "";

            // VALIDATE NUMBER OF PRODUCTS
            while (numberOfProduct <= 0 || !IsChecked)
            {
                Console.WriteLine("Not Valid Number! Please Try Again.");
                IsChecked = int.TryParse(Console.ReadLine(), out numberOfProduct);
            }

            // ADD MORE PRODUCTS LOOP
            do
            {
                for (int i = 1; i <= numberOfProduct; i++)
                {
                    productCounter++;

                    // NAME
                    Console.WriteLine($"Enter Name Of Product Number {productCounter}: ");
                    productName = Console.ReadLine();

                    double number;

                    while (String.IsNullOrWhiteSpace(productName) ||
                           double.TryParse(productName, out number))
                    {
                        Console.WriteLine("Invalid Product Name! Please Enter A Valid Name");
                        productName = Console.ReadLine();
                    }

                    // STOCK
                    Console.WriteLine("Enter Stock: ");
                    IsChecked = int.TryParse(Console.ReadLine(), out stock);

                    while (!IsChecked || stock < 0)
                    {
                        if (!IsChecked)
                        {
                            Console.WriteLine("Converted Not Successed! Please Try Again");
                        }
                        else
                        {
                            Console.WriteLine("Oops Number Is Negative! Please Enter Valid Number");
                        }

                        IsChecked = int.TryParse(Console.ReadLine(), out stock);
                    }

                    // LOW STOCK REPORT
                    if (stock < 5)
                    {
                        Console.WriteLine("Report! Stock Is Low!");
                        Console.WriteLine($"Product Name: {productName}");
                        Console.WriteLine($"Current Stock: {stock}");
                    }

                    // SOLD QUANTITY
                    Console.WriteLine("Enter Sold Quantity: ");
                    IsChecked = int.TryParse(Console.ReadLine(), out soldQuantity);

                    while (!IsChecked || soldQuantity < 0 || soldQuantity > stock)
                    {
                        if (!IsChecked)
                        {
                            Console.WriteLine("Converted Not Successed! Please Try Again");
                        }
                        else if (soldQuantity > stock)
                        {
                            Console.WriteLine("Sale Not Valid! Sold Quantity More Than Stock");
                        }
                        else if (soldQuantity < 0)
                        {
                            Console.WriteLine("Oops Number Is Negative! Please Enter Valid Number");
                        }

                        IsChecked = int.TryParse(Console.ReadLine(), out soldQuantity);
                    }

                    Console.WriteLine("============================================");

                    // TOTAL SALES
                    totalSales += soldQuantity;

                    // BEST SELLING PRODUCT
                    if (productCounter == 1 || soldQuantity > maxSoldQuantity)
                    {
                        maxSoldQuantity = soldQuantity;
                        bestSellingProduct = productName;
                    }

                    // LOWEST SELLING PRODUCT
                    if (productCounter == 1 || soldQuantity < minSoldQuantity)
                    {
                        minSoldQuantity = soldQuantity;
                        lowestSellingProduct = productName;
                    }
                }

                // ASK TO ADD MORE PRODUCTS
                Console.WriteLine("============================================");
                Console.WriteLine("Do You Want To Add More Products? (Y/N)");

                addMore = Console.ReadLine().Trim().ToUpper();

                while (addMore != "Y" && addMore != "N")
                {
                    Console.WriteLine("Invalid Choice! Please Enter Y or N");
                    addMore = Console.ReadLine().Trim().ToUpper();
                }

                // GET ADDITIONAL PRODUCTS COUNT
                if (addMore == "Y")
                {
                    Console.WriteLine("Enter Quantity Of Additional Products:");

                    IsChecked = int.TryParse(Console.ReadLine(), out numberOfProduct);

                    while (!IsChecked || numberOfProduct <= 0)
                    {
                        Console.WriteLine("Invalid Number! Please Try Again");
                        IsChecked = int.TryParse(Console.ReadLine(), out numberOfProduct);
                    }
                }

            } while (addMore == "Y");

            // FINAL REPORT
            Console.WriteLine("============================================");
            Console.WriteLine($"=> Total Sales Quantity = {totalSales}");
            Console.WriteLine("============================================");
            Console.WriteLine($"Best Selling Product: {bestSellingProduct}");
            Console.WriteLine($"Sold Quantity: {maxSoldQuantity}");
            Console.WriteLine("============================================");
            Console.WriteLine($"Lowest Selling Product: {lowestSellingProduct}");
            Console.WriteLine($"Sold Quantity: {minSoldQuantity}");
            Console.WriteLine("============================================");
        }

    }

}



