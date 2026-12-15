using System;
namespace FirstProject
{
    internal class Pharmacy_Inventory_Management_System
    {
        public static void Run()
        {
            //===================
            //= Welcome Message =
            //===================
            Console.WriteLine("=============================== Hello, Sir ================================");
            Console.WriteLine("========== Welcome To Inventory System Of [ El-Shennawy Pharmacy ],=========");
            Console.WriteLine("= Where Your Journey Toward Better Health And Greater Peace Of Mind Begins=");
            Console.WriteLine("===========================================================================");
            //=================================
            // Enter Number Of Products To Register
            //=================================
            Console.Write("How many products do you want to register ? : ");
            bool isValid = int.TryParse(Console.ReadLine(), out int productsCount);
            //===========================
            // Validate Register Products
            //===========================
            while (!isValid || productsCount <= 0)
            {
                if (!isValid)
                {
                    Console.WriteLine("Input Not Converted Please Try Again!");
                    Console.Write("Please Enter Positive Number : ");
                }
                else if (productsCount <= 0)
                {
                    Console.WriteLine("Input Not Valid Number Please Try Again!");
                    Console.Write("Please Enter Positive Number : ");
                }

                isValid = int.TryParse(Console.ReadLine(), out productsCount);
            }
            Console.WriteLine("\n");

            //====================
            // Define Product Name
            //====================
            string[] productName = new string[productsCount];
            Console.WriteLine("======================== Register Name Of Products ========================");

            for (int i = 0; i < productName.Length; i++)
            {
                Console.Write($"Please Enter Name Of Product Number {i + 1} : ");
                productName[i] = Console.ReadLine();

                //======================
                // Validate Product Name
                //======================
                while (string.IsNullOrWhiteSpace(productName[i]))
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
            decimal[] productPrice = new decimal[productsCount];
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
                        Console.WriteLine($"Input Not Converted Please Try Again!");
                        Console.Write($"Please Enter Price Of {productName[i]} : ");
                    }
                    else if (productPrice[i] <= 0)
                    {
                        Console.WriteLine($"Input {productPrice[i]} Not Valid Number Please Try Again!");
                        Console.Write($"Please Enter Price Of {productName[i]} : ");
                    }
                    isValid = decimal.TryParse(Console.ReadLine(), out productPrice[i]);
                }
            }
            Console.WriteLine("\n");

            //=====================
            // Define Product Stock
            //=====================
            int[] productStock = new int[productsCount];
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
                        Console.WriteLine($"Input Not Converted Please Try Again!");
                        Console.Write($"Please Enter Stock Of {productName[i]} : ");
                    }
                    else if (productStock[i] < 0)
                    {
                        Console.WriteLine($"Input {productStock[i]} Not Valid Number Please Try Again!");
                        Console.Write($"Please Enter Stock Of {productName[i]} : ");
                    }
                    isValid = int.TryParse(Console.ReadLine(), out productStock[i]);
                }
            }
            //==========================================
            // Message: Products Registered Successfully
            //==========================================
            Console.WriteLine("\n");
            Console.WriteLine("All Products Registered Successfully!");
            Console.WriteLine("\n");

            Console.WriteLine("Please Enter Any Key To Continue");
            Console.ReadKey();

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
                isValid = int.TryParse(Console.ReadLine(), out int menuChoice);
                while (!isValid || menuChoice <= 0 || menuChoice > 10)
                {
                    if (!isValid)
                    {
                        Console.WriteLine("Input Not Converted Please Try Again!");
                        Console.Write("Please Enter Number Between [ 1 : 10 ] : ");
                    }
                    else if (menuChoice <= 0)
                    {
                        Console.WriteLine("Input Out Of Range Please Try Again!");
                        Console.Write("Please Enter Number Between [ 1 : 10 ] : ");
                    }
                    else if (menuChoice > 10)
                    {
                        Console.WriteLine("Input Out Of Range Please Try Again!");
                        Console.Write("Please Enter Number Between [ 1 : 10 ] : ");
                    }

                    isValid = int.TryParse(Console.ReadLine(), out menuChoice);
                }
                Console.WriteLine("\n");

                switch (menuChoice)
                {
                    case 1:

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
                        int displayReturnChoice;

                        while (!int.TryParse(Console.ReadLine(), out displayReturnChoice) || displayReturnChoice != 0)
                        {
                            Console.Write("Invalid Input! Please Enter 0 : ");
                        }

                        break;
                    case 2:

                        Console.Clear();
                        Console.WriteLine("===================== Display Reverse Products ===========================");
                        Console.WriteLine("\n");
                        for (int i = productsCount - 1; i >= 0; i--)
                        {
                            Console.WriteLine($" Product Name : {productName[i],2}");
                            Console.WriteLine($" Product Price: {productPrice[i],2} EGP");
                            Console.WriteLine($" Product Stock: {productStock[i],2}");
                            Console.WriteLine("\n");
                        }
                        Console.Write("Press 0 To Return To Main Menu : ");
                        int reverseMenuChoice;

                        while (!int.TryParse(Console.ReadLine(), out reverseMenuChoice) || reverseMenuChoice != 0)
                        {
                            Console.Write("Invalid Input! Please Enter 0 : ");
                        }

                        break;
                    case 3:
                        bool isSearchingProduct = true;
                        Console.Clear();
                        Console.WriteLine("======================= Search For A Product =============================");
                        Console.WriteLine("\n");

                        string searchedProductName;

                        while (isSearchingProduct)
                        {
                            Console.Write("Please Enter Name Of The Drug You Want To Search : ");
                            searchedProductName = Console.ReadLine();
                            while (string.IsNullOrWhiteSpace(searchedProductName))
                            {
                                Console.Write("Product Name Not Valid, Please Try Again!");
                                Console.Write("Please Enter Name Of Drug You Want To Search : ");
                                searchedProductName = Console.ReadLine();
                            }

                            bool isSearched = false;
                            int searchedIndex = -1;

                            for (int i = 0; i < productName.Length; i++)
                            {
                                if (string.Equals(searchedProductName, productName[i], StringComparison.OrdinalIgnoreCase))
                                {
                                    isSearched = true;
                                    searchedIndex = i;
                                    break;
                                }
                            }

                            if (isSearched)
                            {
                                Console.WriteLine("\n");
                                Console.WriteLine("Product Found\n");
                                Console.WriteLine("======================= Product Details =============================");
                                Console.WriteLine($"Product Name  : {productName[searchedIndex],2}");
                                Console.WriteLine($"Product Price : {productPrice[searchedIndex],2}");
                                Console.WriteLine($"Product Stock : {productStock[searchedIndex],2}");
                                Console.WriteLine("\n");
                            }
                            else
                            {
                                Console.WriteLine("\n");
                                Console.WriteLine($"The Product {searchedProductName} Not Found\n");
                            }

                            Console.Write("Did You Want To Search For Another Product ? [ Y / N ] : ");
                            char choice;

                            while (!char.TryParse(Console.ReadLine(), out choice) || (char.ToUpper(choice) != 'Y' && char.ToUpper(choice) != 'N'))
                            {
                                Console.Write("\nInvalid Input! Please Enter Y or N : ");
                            }

                            if (char.ToUpper(choice) == 'N')
                            {
                                isSearchingProduct = false;
                                Console.Write("\nPress 0 To Return To Main Menu : ");
                                int searchReturnChoice;
                                while (!int.TryParse(Console.ReadLine(), out searchReturnChoice) || searchReturnChoice != 0)
                                {
                                    Console.Write("\nInvalid Input! Please Enter 0 : ");
                                }
                            }
                        }

                        break;
                    case 4:
                        Console.Clear();
                        Console.WriteLine("======================= Total Inventory Value =============================");
                        Console.WriteLine("\n");

                        decimal totalInventoryValue = 0;

                        for (int i = 0; i < productName.Length; i++)
                        {
                            totalInventoryValue += productPrice[i] * productStock[i];

                        }
                        Console.WriteLine($"Total Inventory Value = {totalInventoryValue}");
                        Console.WriteLine("\n");
                        int inventoryChoice;

                        Console.Write("Press 0 To Return To Main Menu : ");
                        while (!int.TryParse(Console.ReadLine(), out inventoryChoice) || inventoryChoice != 0)
                        {
                            Console.Write("Invalid Input! Please Enter 0 : ");
                        }
                        break;
                    case 5:
                        Console.Clear();
                        Console.WriteLine("======================= Total Stock Quantity ==============================");
                        Console.WriteLine("\n");

                        int totalStockQuantity = 0;

                        for (int i = 0; i < productName.Length; i++)
                        {
                            totalStockQuantity += productStock[i];
                        }
                        Console.WriteLine($"Total Stock Quantity = {totalStockQuantity}");
                        Console.WriteLine("\n");

                        int quantityStockChoice;
                        Console.Write("Press 0 To Return To Main Menu : ");
                        while (!int.TryParse(Console.ReadLine(), out quantityStockChoice) || quantityStockChoice != 0)
                        {
                            Console.Write("Invalid Input! Please Enter 0 : ");
                        }


                        break;
                    case 6:
                        Console.Clear();
                        Console.WriteLine("================== Find The Most Expensive Product =========================");
                        Console.WriteLine("\n");

                        decimal mostExpensiveProduct = productPrice[0];

                        for (int i = 1; i < productName.Length; i++)
                        {
                            if (productPrice[i] >= mostExpensiveProduct)
                            {
                                mostExpensiveProduct = productPrice[i];
                            }
                        }
                        Console.Clear();
                        for (int i = 0; i < productName.Length; i++)
                        {

                            if (productPrice[i] == mostExpensiveProduct)
                            {
                                Console.WriteLine("====================== Most Expensive Product =============================");

                                Console.WriteLine("\n");
                                Console.WriteLine($"Product Name  : {productName[i],2}");
                                Console.WriteLine($"Product Price : {productPrice[i],2}");
                                Console.WriteLine($"Product Stock : {productStock[i],2}");
                                Console.WriteLine("\n");
                            }
                        }


                        Console.Write("Press 0 To Return To Main Menu : ");
                        int choiceExitForMax;

                        while (!int.TryParse(Console.ReadLine(), out choiceExitForMax) || choiceExitForMax != 0)
                        {
                            Console.Write("Invalid Input! Please Enter 0 : ");
                        }
                        break;
                    case 7:
                        Console.Clear();
                        Console.WriteLine("================== Find The Lowest Cost Product ==========================");
                        Console.WriteLine("\n");
                        decimal lowestCostProduct = productPrice[0];
                        for (int i = 1; i < productName.Length; i++)
                        {
                            if (productPrice[i] <= lowestCostProduct)
                                lowestCostProduct = productPrice[i];
                        }
                        Console.Clear();
                        for (int i = 0; i < productName.Length; i++)
                        {
                            if (lowestCostProduct == productPrice[i])
                            {
                                Console.WriteLine("======================= Lowest Cost Product ==============================");
                                Console.WriteLine("\n");
                                Console.WriteLine($"Product Name  : {productName[i],2}");
                                Console.WriteLine($"Product Price : {productPrice[i],2}");
                                Console.WriteLine($"Product Stock : {productStock[i],2}");
                                Console.WriteLine("\n");
                            }
                        }
                        Console.Write("Press 0 To Return To Main Menu : ");
                        int choiceExitForMin;

                        while (!int.TryParse(Console.ReadLine(), out choiceExitForMin) || choiceExitForMin != 0)
                            Console.Write("Invalid Input! Please Enter 0 : ");
                        break;
                    case 8:
                        Console.Clear();
                        Console.WriteLine("========================= Low-Stock Product ===============================");
                        Console.WriteLine("\n");
                        bool isLowStock = false;
                        for (int i = 0; i < productName.Length; i++)
                        {
                            if (productStock[i] < 5)
                                isLowStock = true;
                        }
                        for (int i = 0; i < productName.Length; i++)
                        {
                            if (productStock[i] < 5)
                            {
                                Console.WriteLine("Warning! Low Stock.");
                                Console.WriteLine($"Product {productName[i],2} Has Only {productStock[i],2} Boxes In Stock");
                            }
                        }
                        if (!isLowStock)
                            Console.WriteLine("All products have sufficient stock.");
                        Console.Write("Press 0 To Return To Main Menu : ");
                        int choiceForLowStock;
                        while (!int.TryParse(Console.ReadLine(), out choiceForLowStock) || choiceForLowStock != 0)
                        {
                            Console.Write("Invalid Input! Please Enter 0 : ");
                        }
                        break;
                    case 9:
                        Console.Clear();
                        Console.WriteLine("======================= Update Product Stock =============================");
                        Console.WriteLine("\n");
                        int newStock = 0;
                        bool isUpdatingProduct = true;

                        while (isUpdatingProduct)
                        {
                            Console.Write("Please Enter Product Name : ");
                            string productToUpdate = Console.ReadLine();
                            while (string.IsNullOrWhiteSpace(productToUpdate))
                            {
                                Console.Write("Product Name Not Valid, Please Try Again!");
                                Console.Write("Please Enter Product Name : ");
                                productToUpdate = Console.ReadLine();
                            }

                            bool isProductFound = false;
                            int productIndex = -1;
                            for (int i = 0; i < productName.Length; i++)
                            {
                                if (string.Equals(productToUpdate, productName[i], StringComparison.OrdinalIgnoreCase))
                                {
                                    isProductFound = true;
                                    productIndex = i;
                                    break;
                                }
                            }

                            if (isProductFound)
                            {
                                Console.Clear();
                                Console.WriteLine("\n");
                                Console.WriteLine($"Product {productName[productIndex]} Found\n");
                                Console.WriteLine("======================= Update Product Stock =============================\n");
                                Console.WriteLine($"Current Stock : {productStock[productIndex],2}");
                                Console.WriteLine("\n");
                                Console.Write("Enter New Stock Quantity : ");
                                isValid = int.TryParse(Console.ReadLine(), out newStock);

                                while (!isValid || newStock < 0)
                                {
                                    if (!isValid)
                                    {
                                        Console.WriteLine("Input Not Converted! Please Try Again.");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Stock Cannot Be Negative! Please Try Again.");
                                    }

                                    Console.Write("Enter New Stock Quantity: ");
                                    isValid = int.TryParse(Console.ReadLine(), out newStock);
                                }

                                int oldStock = productStock[productIndex];
                                productStock[productIndex] = newStock;

                                Console.WriteLine("\nStock Updated Successfully!\n");
                                Console.WriteLine($"Product Name : {productName[productIndex],2}");
                                Console.WriteLine($"Old Stock    : {oldStock,2}");
                                Console.WriteLine($"New Stock    : {newStock,2}");
                            }
                            else
                            {
                                Console.WriteLine("\n");
                                Console.WriteLine($"The Product {productToUpdate} Not Found\n");
                            }

                            Console.Write("Did You Want To Update Stock For Another Product ? [ Y / N ] : ");
                            char updateChoice;

                            while (!char.TryParse(Console.ReadLine(), out updateChoice) || (char.ToUpper(updateChoice) != 'Y' && char.ToUpper(updateChoice) != 'N'))
                            {
                                Console.Write("Invalid Input! Please Enter Y or N : ");
                            }

                            if (char.ToUpper(updateChoice) == 'N')
                            {
                                isUpdatingProduct = false;
                                Console.Write("\nPress 0 To Return To Main Menu : ");
                                int updateReturnChoice;
                                while (!int.TryParse(Console.ReadLine(), out updateReturnChoice) || updateReturnChoice != 0)
                                {
                                    Console.Write("Invalid Input! Please Enter 0 : ");
                                }
                            }
                        }

                        break;
                    case 10:
                        Console.WriteLine("\n");
                        Console.Clear();
                        Console.WriteLine("\n");

                        Console.WriteLine("===========================================================================");
                        Console.WriteLine("============ Thank You For Using Our PHARMACY INVENTORY SYSTEM ============");
                        Console.WriteLine("=============== We Wish You Continued Health And Well-Being ===============");
                        Console.WriteLine("===========================================================================");
                        isRunning = false;
                        break;

                }



            }
        }
    }
}