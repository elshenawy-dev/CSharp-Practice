using System;
using System.Collections.Generic;
using System.Text;

namespace FirstProject
{
    internal class  Compare_3_Numbers
    {
         public static void Run()
         {

            Console.WriteLine("Welcome To Compare 3 Numbers ");

            Console.WriteLine(" Palease  Enter Number 1 : ");

            double dFirstNumber = 0, dSecondNumber = 0, dTherdNumber = 0;

            bool bIsConverted = double.TryParse(Console.ReadLine(), out dFirstNumber);
            if (!bIsConverted)
            {
                Console.WriteLine("Please Enter Valid Number Again !");
                return;
            }

            Console.WriteLine(" Palease  Enter Number 2 : ");

            bIsConverted = double.TryParse(Console.ReadLine(), out dSecondNumber);
            if (!bIsConverted)
            {
                Console.WriteLine("Please Enter Valid Number Again !");
                return;
            }

            Console.WriteLine(" Palease  Enter Number 3 : ");

            bIsConverted = double.TryParse(Console.ReadLine(), out dTherdNumber);
            if (!bIsConverted)
            {
                Console.WriteLine("Please Enter Valid Number Again !");
                return;
            }

            // Compare the three numbers
            if (dFirstNumber > dSecondNumber && dFirstNumber > dTherdNumber)
                Console.WriteLine($"The First Number {dFirstNumber} Is Greater Than Other Numbers");
            else if (dSecondNumber > dFirstNumber && dSecondNumber > dTherdNumber)
                Console.WriteLine($"The Second Number {dSecondNumber} Is Greater Than Other Numbers");
            else if (dTherdNumber > dFirstNumber && dTherdNumber > dSecondNumber)
                Console.WriteLine($"The Therd Number {dTherdNumber} Is Greater Than Other Numbers");
            else if (dFirstNumber == dSecondNumber && dFirstNumber > dTherdNumber)
                Console.WriteLine($"The First & Second Numbers Are Equals => {dFirstNumber} And Greater Than Therd Number");
            else if (dSecondNumber == dTherdNumber && dSecondNumber > dFirstNumber)
                Console.WriteLine($"The Second & Therd Numbers Are Equals => {dSecondNumber} And Greater Than First Number");
            else if (dFirstNumber == dTherdNumber && dFirstNumber > dSecondNumber)
                Console.WriteLine($"The First & Therd Numbers Are Equals => {dFirstNumber} And Greater Than Second Number");
            else
                Console.WriteLine($"All Numbers Are Equals => {dFirstNumber}");

            //double dFirstNumber;
            //double dSecondNumber;
            //double dThirdNumber;
            //bool bIsConvertied;

            //// print welcome message
            //Console.WriteLine("Welcome to the number comparison program!");

            //// ask user to enter first number
            //Console.WriteLine("Please enter the first number:");
            //bIsConvertied = double.TryParse(Console.ReadLine(), out dFirstNumber);
            //if (!bIsConvertied)
            //{
            //    Console.WriteLine("Invalid input. Please enter a valid number.");
            //    return;
            //}

            //// ask user to enter second number
            //Console.WriteLine("Please enter the second number:");
            //bIsConvertied = double.TryParse(Console.ReadLine(), out dSecondNumber);
            //if (!bIsConvertied)
            //{
            //    Console.WriteLine("Invalid input. Please enter a valid number.");
            //    return;
            //}

            //// ask user to enter third number
            //Console.WriteLine("Please enter the third number:");
            //bIsConvertied = double.TryParse(Console.ReadLine(), out dThirdNumber);
            //if (!bIsConvertied)
            //{
            //    Console.WriteLine("Invalid input. Please enter a valid number.");
            //    return;
            //}

            ////calculate which number is the largest and which is the smallest
            //if (dFirstNumber > dSecondNumber && dFirstNumber > dThirdNumber)
            //    Console.WriteLine("Largest number is: " + dFirstNumber);
            //else if (dSecondNumber > dFirstNumber && dSecondNumber > dThirdNumber)
            //    Console.WriteLine("Largest number is: " + dSecondNumber);
            //else if (dThirdNumber > dFirstNumber && dThirdNumber > dSecondNumber)
            //    Console.WriteLine("Largest number is: " + dThirdNumber);
            //else if (dFirstNumber == dSecondNumber && dFirstNumber > dThirdNumber)
            //    Console.WriteLine("First and second numbers are equal and largest than the third number.");
            //else if (dFirstNumber == dThirdNumber && dFirstNumber > dSecondNumber)
            //    Console.WriteLine("First and third numbers are equal and largest than the second number.");
            //else if (dSecondNumber == dThirdNumber && dSecondNumber > dFirstNumber)
            //    Console.WriteLine("Second and third numbers are equal and largest than the first number.");
            //else
            //    Console.WriteLine("All three numbers are equal.");

            //// print end message
            //Console.WriteLine("Thank you for using the number comparison program!");


            //// welcome to user 
            //Console.WriteLine("Welcome To Compare 3 Numbers ");

            ////  ask user to enter 3 numbers and take it from user

            //Console.WriteLine(" Palease  Enter Number 1 : ");

            //double dFirstNumber = 0, dSecondNumber = 0, dTherdNumber = 0;

            //bool bIsConverted = double.TryParse(Console.ReadLine(), out dFirstNumber);
            //if (!bIsConverted)
            //{
            //    Console.WriteLine("Please Enter Valid Number Again !");
            //    return;
            //}

            //Console.WriteLine(" Palease  Enter Number 2 : ");

            //bIsConverted = double.TryParse(Console.ReadLine(), out dSecondNumber);
            //if (!bIsConverted)
            //{
            //    Console.WriteLine("Please Enter Valid Number Again !");
            //    return;
            //}
            //Console.WriteLine(" Palease  Enter Number 3 : ");

            //bIsConverted = double.TryParse(Console.ReadLine(), out dTherdNumber);
            //if (!bIsConverted)
            //{
            //    Console.WriteLine("Please Enter Valid Number Again !");
            //    return;
            //}

            //if (dFirstNumber == dSecondNumber && dFirstNumber == dTherdNumber)
            //    Console.WriteLine($"All Numbers Are Equals => {dFirstNumber}");
            //else if (dFirstNumber == dSecondNumber && dFirstNumber > dTherdNumber)
            //    Console.WriteLine($"The First & Second Numbers Are Equals => {dFirstNumber} And Greater Than Therd Number");
            //else if (dSecondNumber == dTherdNumber && dSecondNumber > dFirstNumber)
            //    Console.WriteLine($"The Second & Therd Numbers Are Equals => {dSecondNumber} And Greater Than First Number");
            //else if (dFirstNumber == dTherdNumber && dFirstNumber > dSecondNumber)
            //    Console.WriteLine($"The First & Therd Numbers Are Equals => {dFirstNumber} And Greater Than Second Number");
            //else if (dFirstNumber > dSecondNumber && dFirstNumber > dTherdNumber)
            //    Console.WriteLine($"The First Number {dFirstNumber} Is Greater Than Other Numbers");
            //else if (dSecondNumber > dFirstNumber && dSecondNumber > dTherdNumber)
            //    Console.WriteLine($"The Second Number {dSecondNumber} Is Greater Than Other Numbers");
            //else
            //    Console.WriteLine($"The Therd Number {dTherdNumber} Is Greater Than Other Numbers");

            // check numbers
            //if (dFirstNumber> dSecondNumber)
            //{
            //    if(dFirstNumber> dTherdNumber)
            //        Console.WriteLine($"The First Number {dFirstNumber} Is Greater Than Other Numbers");
            //    else
            //        Console.WriteLine($"The Therd Number {dTherdNumber} Is Greater Than Other Numbers");
            //}
            //else 
            //{
            //    if (dSecondNumber > dTherdNumber)
            //        Console.WriteLine($"The Second Number {dSecondNumber} Is Greater Than Other Numbers");
            //    else
            //        Console.WriteLine($"The Therd Number {dTherdNumber} Is Greater Than Other Numbers");
            //}




            //if (dFirstNumber> dSecondNumber)
            //{
            //    if (dFirstNumber > dTherdNumber)
            //    {
            //        Console.WriteLine("The First Number Is Greater Than Other Numbers");
            //        return;
            //    }
            //}
            //if(dSecondNumber > dTherdNumber)
            //{
            //    if (dSecondNumber > dFirstNumber)
            //    {
            //        Console.WriteLine("The Second Number Is Greater Than Other Numbers");
            //        return;

            //    }
            //}
            //if(dTherdNumber > dFirstNumber)
            //{
            //    if (dTherdNumber > dSecondNumber)
            //    {
            //        Console.WriteLine("The Therd Number Is Greater Than Other Numbers");
            //        return;

            //    }
            //}
            Console.ReadKey();

        }
    }
}
