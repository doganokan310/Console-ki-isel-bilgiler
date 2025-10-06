using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Console_kişisel_bilgiler
{
    class Program
    {
        static void Main(string[] args)
        {
            string ad = "Okan",soyadı="Doğan";
            int yaş = 26,kilo = 80,boy=168;
            Console.Write("Adı soyadı:{0}{1}Boyu:{2}kilosu:{3}yaşı{4}", ad, soyadı, boy, kilo, yaş);
            Console.ReadKey();
        }
    }
}
