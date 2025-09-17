using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programa2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Students who wish to enter");
            int Quantity = int.Parse(Console.ReadLine());

            string[] Names = new string[Quantity];

            for(int i=0;i<Names.Length;i++)
            {
                Console.WriteLine($"Student's name {i+1}");
                Names[i] = Console.ReadLine();
            }
            Console.WriteLine("\n--List of Names--");
            foreach(string name in Names)
            {
                Console.WriteLine(name);
            }
        }
    }
}
