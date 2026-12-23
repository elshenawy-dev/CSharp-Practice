using System;
using System.Collections.Generic;
using System.Text;

namespace FirstProject.Methods_Practice
{
    internal class Methods
    {

        public static void Run()
        {

            string str = "Hello World";
            Console.WriteLine(str.IndexOf("o"));
            int[] numbers = { 1, 2, 3, 4, 5 };
            int sum = numbers.Where(n => n > 2).Sum();
            Console.WriteLine(sum);



            WelcomMassage();
            PharmacyName();
            decimal totalPrice = CalculateProductTotal(productPrice: 100m);
            decimal totalPrice2 = CalculateProductTotal(productPrice: 100m, productQuantity: 3);
            decimal totalPrice3 = CalculateProductTotal(productPrice: 100m, discount: 10, productQuantity: 3);
            DisplayFinalTotal(totalPrice);
            DisplayFinalTotal(totalPrice2);
            DisplayFinalTotal(totalPrice3);

            int productStock = 20;
            UpdateProductStock(ref productStock);

            Console.WriteLine($"Product Stock : {productStock}");
            GetProductStock(out productStock);
            Console.WriteLine($"Product Stock : {productStock}");
            UpdatePrice(totalPrice);

            decimal price = 100m;
            int quantity = 5;
            CalculateInventoryValue(price, quantity);
            int stock = 20;

            UpdateStock(stock);
            UpdateStock(ref stock);
            DisplayStock(in stock);


            decimal total = CalculateProductsTotal(100m, 150m, 200m, 50m, 300m);


            ClosingMassage();
        }
        static decimal CalculateProductsTotal(params decimal[] prices)
        {
            decimal total = 0;
            foreach (decimal price in prices)
            {
                total += price;
            }
            return total;
        }
        static void UpdateStock(int stock)
        {
            stock = 30;
        }
        static void UpdateStock(ref int stock)
        {
            stock = 40;
        }
        static void DisplayStock(in int stock)
        {
            Console.WriteLine(stock);
        }
        static void CalculateInventoryValue(in decimal productPrice, in int productQuantity) => Console.WriteLine($"Inventory Value = {productPrice * productQuantity}");
        static void UpdatePrice(in decimal price)
        {
            Console.WriteLine($"Product Price : {price}");

        }
        static void GetProductStock(out int stock) => stock = 50;
        static void UpdateProductStock(ref int productStock)
        {
            productStock += 15;
        }
        static decimal CalculateProductTotal(decimal productPrice)
        {

            return productPrice;
        }
        static decimal CalculateProductTotal(decimal productPrice, int productQuantity)
        {
            decimal totalPrice = (productPrice * productQuantity);
            return totalPrice;
        }
        static decimal CalculateProductTotal(decimal productPrice, int productQuantity, decimal discount)
        {
            decimal totalPrice = ((productPrice * productQuantity) - ((productPrice * productQuantity) * (discount / 100)));
            return totalPrice;
        }
        static void DisplayFinalTotal(decimal totalPrice) => Console.WriteLine($"Total Price = {totalPrice}");
        static void WelcomMassage() => Console.WriteLine("Hello,Sir Welcome To Our Pharmacy");
        static void PharmacyName() => Console.WriteLine("Elahenawy Pharmacy");
        static void ClosingMassage() => Console.WriteLine("Thank You For Visiting Our Pharmacy!");

    }
}
