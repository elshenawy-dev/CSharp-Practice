using System;
using System.Collections.Generic;
using System.Text;

namespace FirstProject
{
    internal class Switch_Case
    {
        public static void Run()
        {
            // welcome to user
            Console.WriteLine("============== Welcome To Our System =============\n");

            // choose number of department
            Console.WriteLine("Please Sellect Pharmacy Department : \n"+
                " 1- Drugs.\n"+
                " 2- Skin care.\n");
            int nMainDepartment = 0;
            // convertion
            bool bIsConverted = int.TryParse(Console.ReadLine(),out nMainDepartment);
            //check the convertion
            if(!bIsConverted)
            {
                Console.WriteLine(" Please Enter Valid Value !");
                return;
            }

            

            // first switch for department
            switch(nMainDepartment)
            {
               
                
                case 1:
                    Console.WriteLine(" Drugs ");
                    Console.Clear();

                    int nDrugsDepartment = ReadChoise("Please Sellect Drugs Department : \n" +
                           " 1- NSAIDS.\n" +
                           " 2- VITAMINS.\n" +
                           " 3- ANTI-BIOTICS.\n");

                    switch (nDrugsDepartment)
                    {
                        case 1:
                            Console.Clear();
                            Console.WriteLine("NSAIDS");
                            int nNSAIDS = ReadChoise("Please Sellect NSAIDE Drugs : \n" +
                                  " 1- Brufen.\n" +
                                  " 2- Cataflam.\n" +
                                  " 3- Bristaflam.\n");


                            //Console.WriteLine("Please Sellect NSAIDE Drugs : \n" +
                            //      " 1- Brufen.\n" +
                            //      " 2- Cataflam.\n" +
                            //      " 3- Bristaflam.\n");


                            //// convertion
                            //bIsConverted = int.TryParse(Console.ReadLine(), out nNSAIDS);
                            ////check the convertion
                            //if (!bIsConverted)
                            //{
                            //    Console.WriteLine(" Please Enter Valid Value !");
                            //    return;
                            //}
                            switch (nNSAIDS)
                            {
                                case 1:
                                    Console.WriteLine("Brufen");
                                    break;
                                case 2:
                                    Console.WriteLine("Cataflam");
                                    break;
                                case 3:
                                    Console.WriteLine("Bristaflam");
                                    break;

                                default:
                                    Console.WriteLine(" Not Valid Chooise !");
                                    break;
                            }
                            break;
                        case 2:
                            Console.Clear();
                            Console.WriteLine("VITAMINS");

                            int nVITAMINS = ReadChoise("Please Sellect Vitamins : \n" +
                                   " 1- Limitless Omega-3.\n" +
                                   " 2- Limitless Men Max.\n" +
                                   " 3- Limitless Women Max.\n");

                            //Console.WriteLine("Please Sellect Vitamins : \n" +
                            //       " 1- Limitless Omega-3.\n" +
                            //       " 2- Limitless Men Max.\n" +
                            //       " 3- Limitless Women Max.\n");

                            //// convertion
                            //bIsConverted = int.TryParse(Console.ReadLine(), out nVITAMINS);
                            ////check the convertion
                            //if (!bIsConverted)
                            //{
                            //    Console.WriteLine(" Please Enter Valid Value !");
                            //    return;
                            //}

                            switch (nVITAMINS)
                            {
                                case 1:
                                    Console.WriteLine("Limitless Omega-3");
                                    break;
                                case 2:
                                    Console.WriteLine("Limitless Men Max");
                                    break;
                                case 3:
                                    Console.WriteLine("Limitless Women Max");
                                    break;

                                default:
                                    Console.WriteLine(" Not Valid Chooise !");
                                    break;
                            }
                            break;
                        case 3:
                            Console.Clear();
                            Console.WriteLine("ANTI-BIOTICS");

                            int nANTI_B = ReadChoise("Please Sellect ANTI-BIOTIC : \n" +
                                   " 1- Augmnetin.\n" +
                                   " 2- Xithro_max.\n" +
                                   " 3- Averozolid.\n");


                            //Console.WriteLine("Please Sellect ANTI-BIOTIC : \n" +
                            //       " 1- Augmnetin.\n" +
                            //       " 2- Xithro_max.\n" +
                            //       " 3- Averozolid.\n");

                            //// convertion
                            //bIsConverted = int.TryParse(Console.ReadLine(), out nANTI_B);
                            ////check the convertion
                            //if (!bIsConverted)
                            //{
                            //    Console.WriteLine(" Please Enter Valid Value !");
                            //    return;
                            //}

                            switch (nANTI_B)
                            {
                                case 1:
                                    Console.WriteLine("Augmnetin");
                                    break;
                                case 2:
                                    Console.WriteLine("Xithro_max");
                                    break;
                                case 3:
                                    Console.WriteLine("Averozolid");
                                    break;

                                default:
                                    Console.WriteLine(" Not Valid Chooise !");
                                    break;
                            }
                            break;
                        default:
                            Console.WriteLine(" Not Valid Chooise !");
                            break;

                        
                    }


                    break;
                case 2:
                    Console.Clear();
                    Console.WriteLine(" Skin Care ");
                    int nSkinCareDepartment = ReadChoise("Please Sellect Skin Care Department : \n" +
                           " 1- Facial Cleanser.\n" +
                           " 2- Facial Serum.\n" +
                           " 3- Facial Moisturising\n");


                    //Console.WriteLine("Please Sellect Skin Care Department : \n" +
                    //       " 1- Facial Cleanser.\n" +
                    //       " 2- Facial Serum.\n" +
                    //       " 3- Facial Moisturising\n");

                    //// convertion
                    //bIsConverted = int.TryParse(Console.ReadLine(), out nSkinCareDepartment);
                    ////check the convertion
                    //if (!bIsConverted)
                    //{
                    //    Console.WriteLine(" Please Enter Valid Value !");
                    //    return;
                    //}

                    switch (nSkinCareDepartment)
                    {
                        case 1:
                            Console.Clear();
                            Console.WriteLine("Facial Cleanser");

                            int nFacialCleanser = ReadChoise("Please Sellect Facial Cleanser : \n" +
                                  " 1- DA Acti-Clear Facial Cleanser.\n" +
                                  " 2- Vacation Sebium Control Cleanser.\n" +
                                  " 3- Aleijon Facial Cleanser & Tonner.\n");


                            //Console.WriteLine("Please Sellect Facial Cleanser : \n" +
                            //      " 1- DA Acti-Clear Facial Cleanser.\n" +
                            //      " 2- Vacation Sebium Control Cleanser.\n" +
                            //      " 3- Aleijon Facial Cleanser & Tonner.\n");

                            //// convertion
                            //bIsConverted = int.TryParse(Console.ReadLine(), out nFacialCleanser);
                            ////check the convertion
                            //if (!bIsConverted)
                            //{
                            //    Console.WriteLine(" Please Enter Valid Value !");
                            //    return;
                            //}

                            switch (nFacialCleanser)
                            {
                                case 1:
                                    Console.WriteLine("DA Acti-Clear Facial Cleanser");
                                    break;
                                case 2:
                                    Console.WriteLine("Vacation Sebium Control Cleanser");
                                    break;
                                case 3:
                                    Console.WriteLine("Aleijon Facial Cleanser & Tonner");
                                    break;

                                default:
                                    Console.WriteLine(" Not Valid Chooise !");
                                    break;
                            }
                            break;
                        case 2:
                            Console.Clear();
                            Console.WriteLine("Facial Serum");

                            int nFacialSerum = ReadChoise("Please Sellect Facial Serum : \n" +
                                   " 1- The Ordinary Anti-Wrinkle Serum.\n" +
                                   " 2- See-Lit Niacinamide Serum.\n" +
                                   " 3- EVA Hyalouronic_acid Serum.\n");


                            //Console.WriteLine("Please Sellect Facial Serum : \n" +
                            //       " 1- The Ordinary Anti-Wrinkle Serum.\n" +
                            //       " 2- See-Lit Niacinamide Serum.\n" +
                            //       " 3- EVA Hyalouronic_acid Serum.\n");

                            //// convertion
                            //bIsConverted = int.TryParse(Console.ReadLine(), out nFacialSerum);
                            ////check the convertion
                            //if (!bIsConverted)
                            //{
                            //    Console.WriteLine(" Please Enter Valid Value !");
                            //    return;
                            //}

                            switch (nFacialSerum)
                            {
                                case 1:
                                    Console.WriteLine("The Ordinary Anti-Wrinkle Serum");
                                    break;
                                case 2:
                                    Console.WriteLine("See-Lit Niacinamide Serum");
                                    break;
                                case 3:
                                    Console.WriteLine("EVA Hyalouronic_acid Serum");
                                    break;

                                default:
                                    Console.WriteLine(" Not Valid Chooise !");
                                    break;
                            }
                            break;
                        case 3:
                            Console.Clear();
                            Console.WriteLine("Facial Moisturising");

                            int nFacialMoist = ReadChoise("Please Sellect Facial Moisturising : \n" +
                                   " 1- Aleijon Moisturising Gel.\n" +
                                   " 2- DA Moisturising Cream_Gel.\n" +
                                   " 3- HAYAH Sebaclar Gel.\n");


                            //Console.WriteLine("Please Sellect Facial Moisturising : \n" +
                            //       " 1- Aleijon Moisturising Gel.\n" +
                            //       " 2- DA Moisturising Cream_Gel.\n" +
                            //       " 3- HAYAH Sebaclar Gel.\n");

                            //// convertion
                            //bIsConverted = int.TryParse(Console.ReadLine(), out nFacialMoist);
                            ////check the convertion
                            //if (!bIsConverted)
                            //{
                            //    Console.WriteLine(" Please Enter Valid Value !");
                            //    return;
                            //}

                            switch (nFacialMoist)
                            {
                                case 1:
                                    Console.WriteLine("Aleijon Moisturising Gel");
                                    break;
                                case 2:
                                    Console.WriteLine("DA Moisturising Cream_Gel");
                                    break;
                                case 3:
                                    Console.WriteLine("HAYAH Sebaclar Gel");
                                    break;

                                default:
                                    Console.WriteLine(" Not Valid Chooise !");
                                    break;
                            }
                            break;

                        default:
                            Console.WriteLine(" Not Valid Chooise !");
                            break;
                    }


                    break;
                default:
                    Console.WriteLine(" Not Valid Chooise !");
                    break;
            }
        }

        static int ReadChoise(string prompt)
        {

            Console.WriteLine(prompt);

            if (!int.TryParse(Console.ReadLine(), out int value))
            {
                Console.WriteLine("Please Enter Valid Value !");
                Environment.Exit(0);
            }

            return value;
        }
    }
}
