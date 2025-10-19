using Personal_Budget_Tracker;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Personal_Budget_Tracker
{
    public class MenuManager
    {
        public void Welcomescreen()
        {
            Console.WriteLine("=== Personal Budget Tracker ===");
            Console.WriteLine("1. Lägg till inkomst");
            Console.WriteLine("2  Visa alla transaktioner");
            Console.WriteLine("3. Visa balans Balans");
            Console.WriteLine("4. Radera transaktioner (built in method)");//uses FindIndex that´s built into C#
            Console.WriteLine("5. Radera transaktioner (min egna lösning)");//uses my own way of finding the index 
            Console.WriteLine("6. Filtrera efter kategori");
            Console.WriteLine("7. Filtrera efter datum");
            Console.WriteLine("8. Sortera efter kategori");
            Console.WriteLine("9. Sortera efter datum");
            Console.WriteLine("10 Visa statistik: antal transaktioner, total inkomst, totala utgifter");
            Console.WriteLine("0. Avsluta");
            Console.Write("Ange nummer för val (0-10): ");
            Console.WriteLine();
        }

    }



}