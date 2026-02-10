using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course_23_Find_Elements_in_a_Range_Using_SortedSet
{
    internal class Program
    {
        static void Main(string[] args)
        {

            SortedSet<int> Set = new SortedSet<int>() { 1, 2, 3, 4, 5 };

            var Between = Set.GetViewBetween(2,4);

            foreach (var item in Between)
            {
                Console.WriteLine(item);
            }

            Console.ReadKey();
        }
    }
}
