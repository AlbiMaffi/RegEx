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
            EsprReg Cerca = new EsprReg("((1[0-9]{2}|2[0-4][0-9]|25[0-5])\\.){3}(1[0-9]{2}|2[0-4][0-9]|25[0-5])");
            string input = Console.ReadLine();
            Cerca.Controlla(input);
            Console.ReadKey();
        }



    }
}