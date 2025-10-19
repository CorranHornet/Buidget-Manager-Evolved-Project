using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Personal_Budget_Tracker
{
    public class BudgetManager
    {
        // Lista som lagrar alla transaktioner
        private List<Transaction> newList = new List<Transaction>();

        // En enkel räknare för att ge varje transaktion ett unikt ID
        private int nextId = 1;

        // metod för att lägga till en transaktion 
            public void AddTransaction()
        {
            Transaction newTransaction = new Transaction();
            newTransaction.Id = nextId++;
            Console.WriteLine("Beskrivning:");
            newTransaction.Description = Console.ReadLine();

            Console.WriteLine("Belopp (positivt för inkomst, negativt för utgift):");
            decimal amount;
            while (!decimal.TryParse(Console.ReadLine(), out amount))
            {
                Console.WriteLine("Ogiltig inmatning. Skriv in ett giltigt tal:");
            }
            newTransaction.Amount = amount;
            Console.WriteLine("Kategori:");
            newTransaction.Category = Console.ReadLine();
            Console.WriteLine("y för att skriva in datum själv annars Enter för att få dagens datum");
            string AddDate = Console.ReadLine();
            if (string.IsNullOrEmpty(AddDate))
            {
                Console.WriteLine("added date automatically");
                newTransaction.Date = DateOnly.FromDateTime(DateTime.Now);
            }
            else
            {
                Console.WriteLine("Skriv in datum (ÅÅ-MM-DD)");
                newTransaction.Date = DateOnly.Parse(Console.ReadLine());
            }


            newList.Add(newTransaction);


        }



        // Tom metod för att visa alla transaktioner
        public void ShowAll()
        {
        }

        // Tom metod för att beräkna balans
        public decimal CalculateBalance()
        {
            return 0;
        }

        // Tom metod för att ta bort en transaktion
        public void DeleteTransaction(int id)
        {
        }
    }
}
