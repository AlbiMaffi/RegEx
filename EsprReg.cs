using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace tpsit
{
    /// <summary>
    /// Classe per fare match e mismatch
    /// </summary>
    public class EsprReg
    {
        private string Espressione;

        //costruttore
        public EsprReg(string espr)
        {
            Espressione = espr;
        }
        //metodo per cambiare espressione regolare
        public void SetEspressione(string espr)
        {
            Espressione = espr;
        }
        //metodo per controllare se c'è una corrispondenza
        public void Controlla(string input)
        {
            bool isMatch = Regex.IsMatch(@input, Espressione);

            if (isMatch)
                Console.WriteLine("coincidono");
            else
                Console.WriteLine("non coincidono");
        }

    }
}