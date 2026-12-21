using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace FirstProject.String_Formating_Practice
{
    internal class Formating_Practice
    {
        public static void Run()
        {
           
        }
        public static void PharmacyReportRandomPractice()
        {
            string productName = "Panadol";
            decimal price = 125.5m;
            int quantity = 3;
            decimal discount = 10;


            Console.WriteLine($"Product Name  : {productName}");
            Console.WriteLine($"Product Price : {price:F2} EGP"); // Format Specifier ==> F ==> Fixed Point Formating  2 ==> 2 movement
            Console.WriteLine($"Quantity      : {quantity}");
            Console.WriteLine($"Discount      : {discount}%");
            Console.WriteLine($"Price Befor Discount : {(price * quantity):F2} EGP");
            Console.WriteLine($"Amount Of Discount : {(((price * quantity) / 100) * discount):F2} EGP");
            Console.WriteLine($"Price After Discount : {((price * quantity) - (((price * quantity) / 100) * discount)):F2} EGP");

            decimal price2 = 1250.5m;
            Console.WriteLine($"{price2:F2}");
            Console.WriteLine($"{price2:N2}");
            Console.WriteLine($"{price2:C2}");
            Console.WriteLine($"{price2:P2}");


            decimal price3 = 1250.5m;

            CultureInfo usCulture = new CultureInfo("en-US");
            CultureInfo ukCulture = new CultureInfo("en-GB");
            CultureInfo egCulture = new CultureInfo("en-EG");

            Console.WriteLine(price.ToString("C2", usCulture));
            Console.WriteLine(price.ToString("C2", ukCulture));
            Console.WriteLine(price.ToString("C2", egCulture));


            decimal discount2 = 0.15m;

            Console.WriteLine(discount2.ToString("0%"));
            Console.WriteLine(discount2.ToString("0.00%"));


            //string product1 = "Panadol";
            //string product2 = "Brufen";
            //string product3 = "Vitamin C";

            //Console.WriteLine($"{product1,-15}");
            //Console.WriteLine($"{product2,-15}");
            //Console.WriteLine($"{product3,-15}");


            string product1 = "Panadol";
            decimal price1 = 125.5m;
            int quantity1 = 10;

            string product2 = "Brufen";
            decimal price22 = 85m;
            int quantity2 = 25;

            string product3 = "Vitamin C";
            decimal price33 = 60.75m;
            int quantity3 = 8;

            Console.WriteLine($"{"Product",-15} {"Price",-15} {"Quantity",-15} {"Total Value",-15}");
            Console.WriteLine("-------------------------------------------------------------------");
            Console.WriteLine($"{product1,-15} {price1,-15:N2} {quantity1,-15} {(price1 * quantity1),-15:N2}");
            Console.WriteLine($"{product2,-15} {price22,-15:N2} {quantity2,-15} {(price22 * quantity2),-15:N2}");
            Console.WriteLine($"{product3,-15} {price33,-15:N2} {quantity3,-15} {(price33 * quantity3),-15:N2}");



            string productNamen = "Panadol";
            decimal pricen = 125.5m;
            int quantityn = 3;
            decimal discountn = 0.10m;

            decimal subTotal = pricen * quantityn;
            decimal discountAmount = subTotal * discountn;
            decimal finalTotal = subTotal * discountAmount;

            string result = string.Format(
                "{0,-20}: {1,15}\n" +
                "{2,-20}: {3,15:N2}\n" +
                "{4,-20}: {5,15}\n" +
                "{6,-20}: {7,15:P2}\n" +
                "{8,-20}: {9,15:N2}\n" +
                "{10,-20}: {11,15:N2}\n" +
                "{12,-20}: {13,15:N2}",

                "Product Name", productNamen,
                "Price", pricen,
                "Quantity", quantityn,
                "Discount", discountn,
                "Sub Total", subTotal,
                "Discount Amount", discountAmount,
                "Final Total", finalTotal
            );

            Console.WriteLine(new string('=', 70));
            Console.WriteLine(result);
            Console.WriteLine(new string('=', 70));

            Console.WriteLine(
                string.Format(

                new CultureInfo("en-EG"),
                " Product price : {0:C2}",
                pricen
                )
                );

            string input = "1250.5";

            bool success = decimal.TryParse(input,
                NumberStyles.Number,
                new CultureInfo("en-US"),
                out decimal Price);

            if (success)
            {
                Console.WriteLine(Price);
            }
            else
            {

                Console.WriteLine("Invalid Price");
            }
            Console.WriteLine(new string('=', 70));

            decimal pricee = 1500.75m;

            CultureInfo usCulture1 = new CultureInfo("en-US");
            CultureInfo deCulture2 = new CultureInfo("de-DE");
            CultureInfo egCulture3 = new CultureInfo("en-EG");

            Console.WriteLine(pricee.ToString("N2", usCulture1));
            Console.WriteLine(pricee.ToString("N2", deCulture2));
            Console.WriteLine(pricee.ToString("N2", egCulture3));
            Console.WriteLine(new string('=', 70));

            Console.WriteLine(pricee.ToString("C2", usCulture1));
            Console.WriteLine(pricee.ToString("C2", deCulture2));
            Console.WriteLine(pricee.ToString("C2", egCulture3));
            Console.WriteLine(new string('=', 70));


            DateTime expiryDate = new DateTime(2028, 12, 15);

            Console.WriteLine(expiryDate.ToString("D", usCulture1));
            Console.WriteLine(expiryDate.ToString("D", deCulture2));
            Console.WriteLine(expiryDate.ToString("D", egCulture3));



            string input2 = "1.250,50";

            bool success2 = decimal.TryParse(
                input,
                NumberStyles.Number,
                new CultureInfo("en-EG"),
                out decimal price222
            );

            if (success)
            {
                Console.WriteLine(price222);
            }
            else
            {
                Console.WriteLine("Invalid Price");
            }

        }
        public static void PharmacyReportPractice1()
        {

            // Product Data
            string product1 = "Panadol";
            decimal price1 = 125.5m;
            int quantity1 = 10;
            decimal discount1 = 0.10m;
            DateTime expiryDate1 = new DateTime(2027, 5, 20);

            string product2 = "Brufen";
            decimal price2 = 85m;
            int quantity2 = 25;
            decimal discount2 = 0.15m;
            DateTime expiryDate2 = new DateTime(2027, 8, 15);

            string product3 = "Vitamin C";
            decimal price3 = 60.75m;
            int quantity3 = 8;
            decimal discount3 = 0.05m;
            DateTime expiryDate3 = new DateTime(2028, 1, 10);

            // Calculations
            decimal total1 = price1 * quantity1;
            decimal discountAmount1 = total1 * discount1;
            decimal finalTotal1 = total1 - discountAmount1;

            decimal total2 = price2 * quantity2;
            decimal discountAmount2 = total2 * discount2;
            decimal finalTotal2 = total2 - discountAmount2;

            decimal total3 = price3 * quantity3;
            decimal discountAmount3 = total3 * discount3;
            decimal finalTotal3 = total3 - discountAmount3;

            // Inventory Report
            Console.WriteLine("========== PHARMACY INVENTORY REPORT ==========\n");

            Console.WriteLine(
                string.Format(
                    "{0,-15} {1,12} {2,10} {3,12} {4,15}",
                    "Product",
                    "Price",
                    "Quantity",
                    "Discount",
                    "Final Value"
                )
            );

            Console.WriteLine(new string('-', 70));

            Console.WriteLine(
                string.Format(
                    "{0,-15} {1,12:N2} {2,10} {3,12:P2} {4,15:N2}",
                    product1, price1, quantity1, discount1, finalTotal1
                )
            );

            Console.WriteLine(
                string.Format(
                    "{0,-15} {1,12:N2} {2,10} {3,12:P2} {4,15:N2}",
                    product2, price2, quantity2, discount2, finalTotal2
                )
            );

            Console.WriteLine(
                string.Format(
                    "{0,-15} {1,12:N2} {2,10} {3,12:P2} {4,15:N2}",
                    product3, price3, quantity3, discount3, finalTotal3
                )
            );

            // Expiry Dates
            Console.WriteLine("\n========== EXPIRY DATES ==========\n");

            Console.WriteLine($"{product1,-15}: {expiryDate1:dddd, dd MMMM yyyy}");
            Console.WriteLine($"{product2,-15}: {expiryDate2:dd/MM/yyyy}");
            Console.WriteLine($"{product3,-15}: {expiryDate3:MMMM dd, yyyy}");

            // Summary
            decimal inventoryValue = total1 + total2 + total3;
            int totalQuantity = quantity1 + quantity2 + quantity3;

            Console.WriteLine("\n========== INVENTORY SUMMARY ==========");

            Console.WriteLine($"Total Products  : {3}");
            Console.WriteLine($"Total Quantity  : {totalQuantity:N0}");
            Console.WriteLine($"Inventory Value : {inventoryValue:N2} EGP");
        }
        public static void PharmacyReportPractice2()
        {

            string productName = "Panadol";

            decimal price = 1250.50m;
            int quantity = 3;
            decimal discount = 0.10m;

            decimal subTotal = price * quantity;

            decimal discountAmount = subTotal * discount;

            decimal finalTotal = subTotal - discountAmount;

            DateTime expiryDate = new DateTime(2027, 5, 20);

            CultureInfo usCulture = new CultureInfo("en-US");
            CultureInfo egCulture = new CultureInfo("ar-EG");

            Console.WriteLine("========== PHARMACY SALES REPORT ==========\n");

            Console.WriteLine($"Product Name : {productName}");

            Console.WriteLine(
                $"Unit Price   : {price.ToString("C2", usCulture)}"
            );

            Console.WriteLine($"Quantity     : {quantity}");

            Console.WriteLine($"Discount     : {discount:P2}");

            Console.WriteLine(
                $"Sub Total    : {subTotal.ToString("C2", usCulture)}"
            );

            Console.WriteLine(
                $"Discount     : {discountAmount.ToString("C2", usCulture)}"
            );

            Console.WriteLine(
                $"Final Total  : {finalTotal.ToString("C2", usCulture)}"
            );

            Console.WriteLine();

            Console.WriteLine(
                $"Expiry Date (US): {expiryDate.ToString("D", usCulture)}"
            );

            Console.WriteLine(
                $"Expiry Date (EG): {expiryDate.ToString("D", egCulture)}"
            );

            Console.WriteLine("\n===========================================");
        }
        public static void InventoryReportSystem()
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("        Pharmacy Inventory Report System");
            Console.WriteLine("==============================================");

            // ------------ تسجيل عدد المنتجات علي الأقل 3 منتجات ------------
            CultureInfo inputCulture = CultureInfo.InvariantCulture;

            int productCount;
            while (true)
            {
                Console.Write("How Many Product Do You Want To Enter? ( Minimum 3): ");
                string countText = Console.ReadLine();
                if (!int.TryParse(countText, out productCount))
                    Console.WriteLine("  [Error] Please enter a valid whole number.");
                else if (productCount < 3)
                    Console.WriteLine("  [Error] You must enter at least 3 products.");
                else
                    break;
            }

            int[] productIds = new int[productCount];
            string[] productNames = new string[productCount];
            decimal[] unitPrices = new decimal[productCount];
            int[] stockQuantities = new int[productCount];
            decimal[] discountpercentages = new decimal[productCount];
            DateTime[] expires = new DateTime[productCount];

            for (int i = 0; i < productCount; i++)
            {
                Console.WriteLine("\n");
                Console.WriteLine($"========== Register Product {i + 1} Of {productCount} ==========");
                Console.WriteLine("\n");
                // Product ID
                while (true)
                {
                    Console.Write("Product ID : ");
                    if (!int.TryParse(Console.ReadLine(), out productIds[i]))
                    {
                        Console.WriteLine("  [Error] Product ID must be a whole number.");
                        continue;
                    }
                    if (productIds[i] <= 0)
                    {
                        Console.WriteLine("  [Error] Product ID must be greater than zero.");
                        continue;
                    }
                    // تحقق من عدم تكرار المعرفات الشخصيه
                    bool duplicate = false;
                    for (int j = 0; j < i; j++)
                    {
                        if (productIds[j] == productIds[i])
                        {
                            duplicate = true;
                            break;
                        }
                    }
                    if (duplicate)
                    {
                        Console.WriteLine("  [Error] This Product ID is already used.");
                        continue;
                    }
                    break;
                }
                // Product Name
                while (true)
                {
                    Console.Write("Product Name : ");
                    productNames[i] = Console.ReadLine()?.Trim() ?? "";
                    if (string.IsNullOrWhiteSpace(productNames[i]))
                    {
                        Console.WriteLine("  [Error] Product Name cannot be empty.");
                        continue;
                    }
                    break;
                }
                // Unit Price
                while (true)
                {
                    Console.Write("Unit Price (greater than 0): ");
                    if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, inputCulture, out unitPrices[i]))
                    {
                        Console.WriteLine("  [Error] Unit Price must be a valid number (e.g. 25.50).");
                        continue;
                    }
                    if (unitPrices[i] <= 0)
                    {
                        Console.WriteLine("  [Error] Unit Price must be greater than zero.");
                        continue;
                    }
                    break;
                }
                // Stock Quantity
                while (true)
                {
                    Console.Write("Stock Quantity (0 or more): ");
                    if (!int.TryParse(Console.ReadLine(), out stockQuantities[i]))
                    {
                        Console.WriteLine("  [Error] Stock Quantity must be a whole number.");
                        continue;
                    }
                    if (stockQuantities[i] < 0)
                    {
                        Console.WriteLine("  [Error] Stock Quantity cannot be negative.");
                        continue;
                    }
                    break;
                }
                // Discount Percentage
                while (true)
                {
                    Console.Write("Discount Percentage (0 - 100): ");
                    if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, inputCulture, out discountpercentages[i]))
                    {
                        Console.WriteLine("  [Error] Discount must be a valid number.");
                        continue;
                    }
                    if (discountpercentages[i] < 0 || discountpercentages[i] > 100)
                    {
                        Console.WriteLine("  [Error] Discount must be between 0 and 100.");
                        continue;
                    }
                    break;
                }
                // Expiry Date
                while (true)
                {
                    Console.Write("Expiry Date (dd/MM/yyyy): ");
                    if (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", inputCulture, DateTimeStyles.None, out expires[i]))
                    {
                        Console.WriteLine("  [Error] Invalid date. Use the format dd/MM/yyyy (e.g. 31/12/2027).");
                        continue;
                    }
                    break;
                }
            }

            //  الحســـــابات 
            decimal[] inventoryValues = new decimal[productCount];
            decimal[] discountAmounts = new decimal[productCount];
            decimal[] finalInventoryValues = new decimal[productCount];
            bool[] isExpired = new bool[productCount];

            int totalProducts = productCount;
            int totalStockQuantity = 0;
            decimal totalInventoryValue = 0.0m;
            decimal totalDiscountAmount = 0.0m;
            decimal totalFinalInventoryValue = 0.0m;

            int expiredCount = 0;
            DateTime today = DateTime.Today;


            for (int i = 0; i < productCount; i++)
            {
                inventoryValues[i] = unitPrices[i] * stockQuantities[i];
                discountAmounts[i] = inventoryValues[i] * discountpercentages[i] / 100m;
                finalInventoryValues[i] = inventoryValues[i] - discountAmounts[i];
                isExpired[i] = expires[i].Date < today;

                totalStockQuantity += stockQuantities[i];
                totalInventoryValue += inventoryValues[i];
                totalDiscountAmount += discountAmounts[i];
                totalFinalInventoryValue += finalInventoryValues[i];

                if (isExpired[i])
                    expiredCount++;
            }

            bool showAgain = true;
            while (showAgain)
            {
                Console.WriteLine();
                Console.WriteLine("Choose report culture:");
                Console.WriteLine("  1) en-US");
                Console.WriteLine("  2) de-DE");
                Console.WriteLine("  3) ar-EG");

                // اختيار الـ Culture باستخدام switch
                CultureInfo? culture = null;
                while (culture == null)
                {
                    Console.Write("Your choice (1-3): ");
                    string? choice = Console.ReadLine()?.Trim();

                    switch (choice)
                    {
                        case "1":
                            culture = new CultureInfo("en-US");
                            break;
                        case "2":
                            culture = new CultureInfo("de-DE");
                            break;
                        case "3":
                            culture = new CultureInfo("ar-EG");
                            break;
                        default:
                            Console.WriteLine("  [Error] Please choose 1, 2 or 3.");
                            break;
                    }
                }


                int width = 103;
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine($"=============== Inventory Report On {today.ToString("D", culture)} ================");
                Console.WriteLine(new string('=', width));
                Console.WriteLine();
                Console.WriteLine(new string('=', width));
                Console.WriteLine($"{"ID",-5} " +
                                  $"{"Product Name",-20} " +
                                  $"{"Unit Price",12}" +
                                  $"{"Stock",8} " +
                                  $"{"Discount",10}" +
                                  $"{"Final Value",15}" +
                                  $"{"Expiry Date",-18}" +
                                  $"{"Status",-8}");
                Console.WriteLine(new string('=', width));
                for (int i = 0; i < productCount; i++)
                {
                    Console.WriteLine($"{productIds[i].ToString(culture),-5}" +
                                      $"{productNames[i],-20}" +
                                      $"{unitPrices[i].ToString("N2", culture),12}" +
                                      $"{stockQuantities[i],8}" +
                                      $"{(discountpercentages[i] / 100m).ToString("P2", culture),10}" +
                                      $"{finalInventoryValues[i].ToString("N2", culture),15}" +
                                      $"{expires[i].ToString("dd MMMM yyyy", culture),-18} " +
                                      $"{(isExpired[i] ? "Expired" : "Valid"),-8}");
                }
                Console.WriteLine(new string('=', width));

                Console.WriteLine();
                Console.WriteLine("                FINAL SUMMARY");
                Console.WriteLine();

                Console.WriteLine($"|{"Total Products",-30}" + $"{totalProducts.ToString("N0", culture),15}");
                Console.WriteLine($"|{"Total Stock Quantity",-30}" + $"{totalStockQuantity.ToString("N0", culture),15}");
                Console.WriteLine($"|{"Total Inventory Value",-30} " + $"{totalInventoryValue.ToString("N2", culture),15}");
                Console.WriteLine($"|{"Total Discount Amount",-30} " + $"{totalDiscountAmount.ToString("N2", culture),15}");
                Console.WriteLine($"|{"Total Final Inventory Value",-30} " + $"{totalFinalInventoryValue.ToString("N2", culture),15}");
                Console.WriteLine($"|{"Expired Products",-30}" + $"{expiredCount.ToString("N0", culture),15}");

                Console.WriteLine(new string('=', width));

                Console.WriteLine();
                Console.Write("Show the report again with another culture? (y/n): ");
                showAgain = Console.ReadLine()?.Trim().ToLower() == "y";
            }


            Console.WriteLine();
            Console.WriteLine("Thank you. Press any key to exit...");
            Console.ReadKey();
        }
        public static void MethodsOfString_Practice()
        {
            string word = "a developer can work under preasure for all the time";

            var charch = word.ToArray();
            bool found;

            for (int i = 0; i < charch.Length; i++)
            {
                if (charch[i] == ' ')
                    charch[i] = '-';
            }
            word = new string(charch);
            Console.WriteLine(word);
            int index = word.IndexOf("t");
            Console.WriteLine(index);
            index = word.LastIndexOf("t");
            Console.WriteLine(index);
            found = word.StartsWith("t");
            Console.WriteLine(found);

            found = word.EndsWith("time");
            Console.WriteLine(found);
            if (found) { word = word.Replace("time", "alone"); }
            Console.WriteLine(word);


            string[] wordArray = word.Split('-');

            for (int i = 0; i < wordArray.Length; i++)
            {
                Console.WriteLine(wordArray[i]);
            }

            string newword = word.Substring(word.IndexOf("t"), 5);
            Console.WriteLine(newword);




            Console.WriteLine("in put");
            string input = Console.ReadLine();
            Console.WriteLine("searched");
            string searched = Console.ReadLine();

            bool isFound = input.Contains(searched, StringComparison.OrdinalIgnoreCase);
            Console.WriteLine(isFound);

        }
    }
}