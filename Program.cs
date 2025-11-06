using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tpsit
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("inserisci l'espressione regolare");
            string Exp = Console.ReadLine();
            EsprReg Cerca = new EsprReg(Exp);
            Console.WriteLine("inserisci l'input");
            string input = Console.ReadLine();
            Cerca.Controlla(input);
            Console.ReadKey();
        }



    }
}