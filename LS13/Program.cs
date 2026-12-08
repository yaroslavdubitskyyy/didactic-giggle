using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _08._12._26Lokale_Variablen_und_Aufrufreihenfolge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int wert = 5;
            Berechnen(wert);
            // es wird nie ausgedrückt in die konsole
        }
        static int Berechnen(int zahl) { int resultat = zahl * 2; return resultat; }
    }
}
