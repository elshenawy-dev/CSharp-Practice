using System;
using System.Collections.Generic;
using System.Text;

namespace FirstProject
{
    internal class PharmacySalesAssessment
    {
        public static void Run()
        {


            //============================
            //====== In Put Data =========
            //============================

            string sProductName;
            decimal mProductPrice;
            bool bPrisePares;

            decimal mDescountPersentag;
            bool bDescountParse;

            int nAvailableStock;
            bool bAvailableStockParse;

            int nRequestedStock;
            bool bRequestedStockParse;

            bool bIsProductExpired;
            bool bExpirationParse;

            ReadProductData(
                out sProductName,
                out mProductPrice,
                out bPrisePares,
                out mDescountPersentag,
                out bDescountParse,
                out nAvailableStock,
                out bAvailableStockParse,
                out nRequestedStock,
                out bRequestedStockParse,
                out bIsProductExpired,
                out bExpirationParse
            );


            //==============================
            //====== Validate Data =========
            //==============================

            bool bIsInputValid = ValidateInput(
                sProductName,
                bPrisePares,
                mProductPrice,
                bDescountParse,
                mDescountPersentag,
                bAvailableStockParse,
                nAvailableStock,
                bRequestedStockParse,
                nRequestedStock,
                bExpirationParse
            );



            // ==============================
            // == STOP IF INPUT IS INVALID ==
            // ==============================

            if (!bIsInputValid)
            {
                Console.WriteLine("Cannot Continue! Please Check Your Input.");
                return;
            }


            // ==============================
            // ===== SALE ELIGIBILITY =======
            // ==============================


            bool bCanSell = CheckSaleEligibility(
                    bIsProductExpired,
                    nAvailableStock,
                    nRequestedStock
                );


            // ==============================
            // ======== CALCULATIONS ========
            // ==============================

            decimal mSubTotal = 0;
            decimal mDiscountAmount = 0;
            decimal mFinalTotal = 0;
            if (bCanSell)
            {
                CalculateInvoice(
                    mProductPrice,
                    nRequestedStock,
                    mDescountPersentag,
                    out mSubTotal,
                    out mDiscountAmount,
                    out mFinalTotal
                );
            }


            // ==============================
            // ====== PHARMACY INVOICE ======
            // ==============================

            if (bCanSell)
            {
                PrintInvoice(
                    sProductName,
                    mProductPrice,
                    nRequestedStock,
                    mSubTotal,
                    mDescountPersentag,
                    mDiscountAmount,
                    mFinalTotal
                );
            }
        }

        static void ReadProductData(
                    out string sProductName,
                    out decimal mProductPrice,
                    out bool bPrisePares,
                    out decimal mDescountPersentag,
                    out bool bDescountParse,
                    out int nAvailableStock,
                    out bool bAvailableStockParse,
                    out int nRequestedStock,
                    out bool bRequestedStockParse,
                    out bool bIsProductExpired,
                    out bool bExpirationParse)
        {
            Console.WriteLine("Please Enter Product Name : ");
            sProductName = Console.ReadLine();

            Console.WriteLine("Please Enter Product Price : ");
            bPrisePares = decimal.TryParse(
                Console.ReadLine(), out mProductPrice);

            Console.WriteLine("Please Enter Descount Persentag : ");
            bDescountParse = decimal.TryParse(
                Console.ReadLine(), out mDescountPersentag);

            Console.WriteLine("Please Enter Avilabe Stock : ");
            bAvailableStockParse = int.TryParse(
                Console.ReadLine(), out nAvailableStock);

            Console.WriteLine("Please Enter Requested Stock : ");
            bRequestedStockParse = int.TryParse(
                Console.ReadLine(), out nRequestedStock);

            Console.WriteLine("Please Enter Product Validity Status [ true / false ] : ");
            bExpirationParse = bool.TryParse(
                Console.ReadLine(), out bIsProductExpired);
        }
        static void PrintInvoice(
            string sProductName,
            decimal mProductPrice,
            int nRequestedStock,
            decimal mSubTotal,
            decimal mDescountPersentag,
            decimal mDiscountAmount,
            decimal mFinalTotal)
            {
            // ==============================
            // ====== PHARMACY INVOICE ======
            // ==============================
            // Pharmacy Invoice


                {
                    Console.WriteLine(
                        $"|************ SALES RECEIPT ************\n" +
                        $"| *** Item *** :\t| *** Value *** \n" +
                        $"-----------------------------------------\n\n" +
                        $"| Product Name :\t|{sProductName}\n" +
                        $"-----------------------------------------\n" +

                        $"| Unit Price   :\t|{mProductPrice:F2}\n" +
                        $"-----------------------------------------\n" +

                        $"| Quantity     :\t|{nRequestedStock}\n\n" +


                        $"|************* Calculation **************\n\n" +
                        $"| Calculation  :\t| *** Amount *** \n" +
                        $"-----------------------------------------\n\n" +
                        $"| SubTotal     :\t|{mSubTotal:F2}\n" +
                        $"-----------------------------------------\n" +
                        $"| Discount     :\t|{mDescountPersentag:F2} %\n" +
                        $"-----------------------------------------\n" +
                        $"| Discount Amount :\t|{mDiscountAmount:F2} EGP\n" +
                        $"-----------------------------------------\n" +

                        $"|************* Final Total *************\n\n" +
                        $"| Final Total  :\t|{mFinalTotal:F2} EGP\n" +
                        $"-----------------------------------------\n\n" +
                        $"|*** Thank You For Your Purchase ******\n" +
                        $"    -----------------------------");
                }
            }

        static void CalculateInvoice(
            decimal mProductPrice,
            int nRequestedStock,
            decimal mDescountPersentag,
            out decimal mSubTotal,
            out decimal mDiscountAmount,
            out decimal mFinalTotal)
            {
                mSubTotal = mProductPrice * nRequestedStock;

                mDiscountAmount = (mSubTotal * mDescountPersentag) / 100;

                mFinalTotal = mSubTotal - mDiscountAmount;
            }

        static bool ValidateInput(
            string sProductName,
            bool bPrisePares,
            decimal mProductPrice,
            bool bDescountParse,
            decimal mDescountPersentag,
            bool bAvailableStockParse,
            int nAvailableStock,
            bool bRequestedStockParse,
            int nRequestedStock,
            bool bExpirationParse)
                {
            bool bIsInputValid = true;


            // string validation
            if (String.IsNullOrWhiteSpace(sProductName))
            {
                Console.WriteLine("Invalid Product Name!");
                bIsInputValid = false;
            }
            //bool isEmptyOrWhitespace = String.IsNullOrWhiteSpace(sProductName);

            // check Product Price

            if (!bPrisePares || (mProductPrice <= 0))
            {
                Console.WriteLine("Not valid Price !");
                bIsInputValid = false;
            }

            // check Descount Persentag
            if (!bDescountParse || mDescountPersentag < 0 || mDescountPersentag > 100)
            {
                Console.WriteLine("Not valid Descount !");
                bIsInputValid = false;
            }


            // check Avilable Stock
            if (!bAvailableStockParse || (nAvailableStock < 0))
            {
                Console.WriteLine("Not Valid Stock! ");
                bIsInputValid = false;
            }

            // check Requested Stock
            if (!bRequestedStockParse || (nRequestedStock <= 0))
            {
                Console.WriteLine("Not Valid Number! ");
                bIsInputValid = false;
            }


            // check status of expire

            if (!bExpirationParse)
            {
                Console.WriteLine("Invalid Expiration Status! Please Enter true or false. ");

                bIsInputValid = false;

            }


            return bIsInputValid;

        }



        static bool CheckSaleEligibility(
                bool bIsProductExpired,
                int nAvailableStock,
                int nRequestedStock)
                    {
          if (bIsProductExpired)
          {
              Console.WriteLine("Cannot Sell Product Is Expired!");
              return false;
          }

          if (nRequestedStock <= nAvailableStock)
          {
              Console.WriteLine("Sale Allowed!");
              return true;
          }

          Console.WriteLine("Out Of Stock!");
          return false;
          }
    }
}
