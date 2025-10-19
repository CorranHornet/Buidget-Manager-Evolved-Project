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
        private List<Transaction> transactions = new List<Transaction>();

        // En enkel räknare för att ge varje transaktion ett unikt ID
        private int nextId = 1;

        // Tom metod för att lägga till en transaktion (implementeras senare)
        public void AddTransaction()
        {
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
