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
        private BudgetManager budget = new BudgetManager();
        public bool Welcomescreen(bool isOn)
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
            string userChoice = Console.ReadLine();
            switch (userChoice)
            {

                case "1":
                    budget.AddTransaction();
                    break;

                case "2":
                    break;

                case "3":
                    budget.ShowAll();


                    break;

                case "4":
                    decimal balance = budget.CalculateBalance();
                    Console.WriteLine(balance);
                    break;

                case "5":
                   // budget.DeleteTransaction();
                    break;

                case "6":
                  //  budget.MyDeleteTransaction();
                    break;







               // case "7": budget.Filter("category"); break;
               // case "8": budget.Filter("date"); break;
               // case "9": budget.Sort("category"); break;
                case "10":
              //      budget.Sort("date"); break;
                case "11":
                    
                    break;




                case "0":
                    isOn = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
            return isOn;
        }

    }



}