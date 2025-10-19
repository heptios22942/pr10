using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace pr10
{
    internal class Program
    {
        static void Main(string[] args)
        {
          //  int[] ints = new int[10];
          //  Random random = new Random();
          //for (int i = 0; i < 10; i++)
          //  {
          //      ints[i] = random.Next(0,100);
          //  }
          //  Console.WriteLine("прямой");
          //foreach(var i in ints)
          //  {
          //      Console.Write(i + "  ");
          //  }
          //  Array.Reverse(ints);
          //  Console.WriteLine("обратный");
          //  foreach (var i in ints)
          //  {
          //      Console.Write(i + "  ");
          //  }

          //  int summa = 0;
          //  double average = 0;
          //  int min = ints[0];
          //  int max = 0;
          //  int counter = 0;
          //  int f_min = 0;
          //  int f_max = 0;
          //  foreach (var i in ints)
          //  {
                
          //      summa += i;
          //      if (min > i)
          //      {
          //          min = i;
          //          f_min = counter;

          //      }
          //      if (max < i)
          //      {
          //          max = i;
          //          f_max = counter;
          //      }
          //      counter++;
          //  }
          //  average = summa / counter;
          //  Console.WriteLine($"Сумма = {summa}, Average = {average}, \n Min = {min} na {f_min} \n  Max = {max} na {f_max} ");
          //  Array.Sort(ints);
          //  Console.WriteLine("Сотрированный массив");
          //  foreach (var i in ints)
          //  {
          //      Console.Write(i + "  ");
          //  }
            Console.WriteLine("2 zadanie  ");
            Console.WriteLine();
            int[,] cube = new int [3,3];
            int s_2 = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    cube[i,j] = i+j;
                    Console.Write(string.Format($"{cube[i, j], -5}"));
                    if (i==j)
                    {
                        s_2 += cube[i,j];
                    }
                }
                Console.WriteLine();
            }

            Console.WriteLine("3 zadanie ");

            int[][] jaggedArray = {
    new int[2], 
    new int[3] ,
    new int[4] 
};
            Random rand = new Random();
            for (int i = 0;i < jaggedArray.Length;i++)
            {
                for(int j = 0;j < jaggedArray[i].Length;j++)
                {
                    if (jaggedArray[i] != null)
                    {
                        jaggedArray[i][j] = rand.Next(0,1000);
                        Console.WriteLine($"{jaggedArray[i][j], -5}");
                    }
                    Console.WriteLine();
                }
            }
            Console.WriteLine("4 zadanie ");
            int[] ints_2 = new int[15];
            List<int> polo = new List<int>();
            List<int> minus = new List<int>();
            List<int> raven = new List<int>();
            int rav = rand.Next(-11, 10);
            Console.WriteLine($"Zadannoe chislo = {rav}");
            List<int> nulevoy = new List<int>();
            for (int i = 0;i < ints_2.Length ; i++)
            {
                ints_2[i] = rand.Next(-10,10);
                if (ints_2[i] > 0)
                {
                    polo.Add(ints_2[i]);
                }
                if (ints_2[i] < 0)
                {
                    minus.Add(ints_2[i]);
                }
                if (ints_2[i] == 0)
                {
                    nulevoy.Add(ints_2[i]);
                }
                if (ints_2[i] == rav)
                {
                    raven.Add(i);
                }
            }
            Console.WriteLine("+");
            foreach (int i in polo) { Console.WriteLine(i); }
            Console.WriteLine("-");
            foreach (int i in minus) { Console.WriteLine(i); }
            Console.WriteLine(" null ");
            foreach (int i in nulevoy) { Console.WriteLine(i); }
            Console.WriteLine($" x = {rav}");
            foreach (int i in raven) { Console.WriteLine(i); }
            Console.WriteLine("5 zadanie");
            Console.WriteLine("                Математика    Информатика     Русский    ");
            int[,] ots = new int[5,3];
            double aver = 0;
            double[] naish = new double[5];
            string[] stud = { "Арчи  ", "Шелли ", "Я_3   ", "Джоджо", "Хептос", "Виикс", };
            string teck_stud = "";
            int[] int_3 = new int[3];
            int max_el = 0;
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine();
                teck_stud = stud[i];
                Console.Write($"{stud[i]}");
                for (int j = 0; j<3;j++)
                {
                    ots[i, j] = rand.Next(2, 6);
                    aver += ots[i, j];
                    Console.Write($"              {ots[i,j]}");
                    switch (i)
                    {
                        case 0:
                            {
                                int_3[0] += ots[i, 0];
                                break;
                            }
                        case 1:
                            {
                                int_3[1] += ots[i, 1];
                                break;
                            }
                        case 2:
                            {
                                int_3[2] += ots[i, 2];
                                break;
                            }
                    }
                }
                
                Console.WriteLine();
                naish[i] = aver;
                Console.WriteLine($"average {teck_stud} ball = {(double)(aver/3):f3}");
                aver = 0;
                Console.WriteLine( );
            }
            max_el = Array.IndexOf( int_3, int_3.Max() );
            Console.WriteLine("Самый лучший предмет");
            if (int_3[max_el] >= 15*0.9)
            {
               switch (max_el)
                {
                    case 0: teck_stud = "Математика";break;
                    case 1: teck_stud = "Информатика"; break;
                    case 2: teck_stud = "Русский"; break;
                    
                }
                Console.WriteLine($"{teck_stud}");
            }
            else
            {
                Console.WriteLine("Fuck the school стране нужны реперы");
            }
            
                Console.WriteLine($"Naifishiy sr ball u studenta  {stud[Array.IndexOf(naish, naish.Max())]}");
        }
    }
}
