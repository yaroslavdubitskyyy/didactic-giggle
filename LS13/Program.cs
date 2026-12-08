using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _08._12._2026Ergebnisse_weiterverwenden
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Die erste ist für alle variablen und die zweite ist nur für int und man kann auch return da machen
            Addieren(4, 7);
            Console.WriteLine(Addieren(4, 7));
            ZahlEinlesen(0);
        }
        static int Addieren(int a, int b)
        {
            int summe = a + b;
            return summe;
        }
        static int ZahlEinlesen(int zahl)
        {
            zahl = Convert.ToInt32(int.Parse(Console.ReadLine()));
            return zahl;
        }
    }
}
