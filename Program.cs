using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library_service_use_case
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Library lib1 = new Library();
            //lib1.ImprumutaCarte("book4");

            AntiqueLibrary lib2 = new AntiqueLibrary();
            lib2.ImprumutaCarte("book2");


            //int num1 = new Random().Next(0,100);
            //Console.WriteLine(num1);

            //    int num = 0;
            //    bool res = Convert.ToBoolean(num);
            //    Console.WriteLine(res);
            //}
        }
    }
}
