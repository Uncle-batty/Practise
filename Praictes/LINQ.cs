using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praictes
{
    public static class LINQ
    {
        public static int[] numbers = { 1, 2, 3, 4, 5, 6, 7 };

        public static void OddNumbers()
        {
            //Method syntex 
            var oddNumbers = numbers.Where(num => num % 2 == 0);

            foreach (int num in oddNumbers)
            {
                Console.WriteLine(num);
            }
        }
        public static void EvenNumbers()
        {
            // query syntex looks like SQL
            var evenNumber = from num in numbers
                             where num % 2 == 0
                             select num;


            foreach (int num in evenNumber)
            {
                Console.WriteLine(num);
            }
        }

        public static void filter()
        {

            List<Cust> custs = new List<Cust>
        {
            new Cust {name = "Faiz", age = 30},
            new Cust {name = "Louis", age=30},
            new Cust {name = "Mathhew", age= 222 }

        };

            var age30 = custs.Where(c => c.age == 30);

            foreach (Cust cust in age30)
            {
                Console.WriteLine(cust.name);
            }
        }
    }

    public class Cust
    {
        public string name { get; set; }
        public int age { get; set; }
    }
}
