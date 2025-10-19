using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Personal_Budget_Tracker
{
    public class Transaction
    {
     // Publika fält som lagrar information om en transaktion
        public decimal Amount;
        public string Description;
        public string Category;
        public DateOnly Date = DateOnly.FromDateTime(DateTime.Now);
        public int Id;
        // Metod som visar transaktionens detaljer: ID, beskrivning, belopp (grönt för inkomster, rött för utgifter), datum och kategori
        public void ShowInfo()
        {


            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Beskrivning: {Description}");
            Console.Write("Belopp: ");
            if (Amount >= 0)
            {
                Console.ForegroundColor = ConsoleColor.Green; // Inkomst = grön
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;   // Utgift = röd
            }
            Console.WriteLine($"{Amount} kr");
            Console.ResetColor();
            Console.WriteLine($"Datum: {Date}");
            Console.WriteLine($"Kategori: {Category}");
            Console.WriteLine("------------------------------");
        }
    }
}
