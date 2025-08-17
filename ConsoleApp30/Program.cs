
using System;
using System.Collections.Generic;


namespace ConsoleApp30
{
    internal class Program
    {
        static void Main(string[] args)

        {

            List<string> vazifalar = new List<string>();

            Console.WriteLine("Foydalanuvchi,iltimos vazifalarni kiriting:");
            string str4 = "-bajarilmagan";
            {

                int k;
                int i = 0;
                Console.WriteLine($"Nechta yangi Vazifalarni qushmoqchisiz,sonini kiriting k=:");

                Console.Write("k=");
                k = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Vazifalarni birma-bir kiriting:");
                while (i < k)
                {
                    vazifalar.Add(Console.ReadLine());
                    i++;
                }


            }
            Console.WriteLine("Foydalanuvchi,iltimos vazifalarga aniqlik kiriting,buning uchun quyidagi ruyhatga asosan , 1 dan 3 gacha bulgan raqamni kiriting:");
            Console.WriteLine("1.Vazifa kiritish");
            Console.WriteLine("2.Vazifa uchirish");
            Console.WriteLine("3.Vazifa bajarilganligini belgilash");

            Console.Write("Tartib Raqam ni kiring (Range 1..3):");
            int n = Convert.ToInt32(Console.ReadLine());

            if (n == 1)
            {
                int k = 0;
                int i = 0;
                Console.WriteLine($"Nechta yangi Vazifalarni qushmoqchisiz,sonini kiriting:");

                k = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Vazifalarni birma-bir kiriting:");
                while (i < k)
                {
                    vazifalar.Add(Console.ReadLine());
                    i++;
                }


            }

            if (n == 2)
            {

                Console.WriteLine("Nechta Vazifalarni uchirmoqchisiz, sonini kiriting:");
                int j = 0;
                int c = 0;
                j = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Iltimos uchirmoqchi bulgan vazifalarni kiriting");

                while (c < j)
                {
                    vazifalar.Remove(Console.ReadLine());

                    c++;
                }
            }


            if (n == 3)
            {
                int m = 0;
                Console.WriteLine("Nechta Vazifalarni bajarilganligini belgilamoqchisiz, sonini kiriting:");

                int p = Convert.ToInt32(Console.ReadLine());
                while (m < p)

                {
                    Console.WriteLine("Belgilash uchun vazifa kiriting");
                    string str = Console.ReadLine();

                    string str2 = "-bajarilgan";

                    for (int l = 0; l < vazifalar.Count - 1; l++)
                    {

                        if (vazifalar[l] == str)

                        {
                            vazifalar.Add(vazifalar[l] + str2);
                            vazifalar.Remove(vazifalar[l]);


                        }

                    }
                    m++;
                }
            }

            Console.WriteLine("Siz belgilagan Vazifalar xolati va ruyhati:");
            foreach (string vazifa in vazifalar)
            {
                Console.WriteLine(vazifa);
            }


        }
    }
}




