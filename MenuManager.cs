using Personal_Budget_Tracker;
using System;

namespace Personal_Budget_Tracker
{
    public class MenuManager
    {
        private BudgetManager budget = new BudgetManager();

        public bool Welcomescreen(bool isOn)
        {
            Console.WriteLine("=== Personal Budget Tracker ===");
            Console.WriteLine("1. Lägg till inkomst");
            Console.WriteLine("2. Visa alla transaktioner");
            Console.WriteLine("3. Visa saldo");
            Console.WriteLine("4. Radera transaktioner (built in method)"); // använder FindIndex (om implementerat)
            Console.WriteLine("5. Radera transaktioner (min egna lösning)"); // använder egen lösning
            Console.WriteLine("6. Filtrera efter kategori");
            Console.WriteLine("7. Filtrera efter datum");
            Console.WriteLine("8. Sortera efter kategori");
            Console.WriteLine("9. Sortera efter datum");
            Console.WriteLine("10. Visa statistik: antal transaktioner, total inkomst, totala utgifter");
            Console.WriteLine("11. Spara till fil");
            Console.WriteLine("12. Läs från fil");
            Console.WriteLine("0. Avsluta");
            Console.Write("Ange nummer för val (0-10): ");
            string userChoice = Console.ReadLine();
            Console.WriteLine();

            switch (userChoice)
            {
                case "1":
                    budget.AddTransaction();
                    break;

                case "2":
                    budget.ShowAll();
                    break;

                case "3":
                    decimal balance = budget.CalculateBalance();
                    Console.Write("Saldot är: ");
                    if (balance >= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Green; // Inkomst = grön
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;   // Utgift = röd
                    }
                    Console.WriteLine($"{balance} kr");
                    Console.ResetColor();
                    break;

                case "4":
                    budget.DeleteTransaction(); // Visar bara transaktioner för borttagning, ingen faktisk borttagning
                    break;

                case "5":
                    budget.MyDeleteTransaction(); // Tar bort via egen lösning
                    break;

                case "6":
                    budget.Filter("category");
                    break;

                case "7":
                    budget.Filter("date");
                    break;

                case "8":
                    budget.Sort("category");
                    break;

                case "9":
                    budget.Sort("date");
                    break;

                case "10":
                    var summary = budget.sumOfnegative();
                    Console.WriteLine($"Summan av inkomster: {summary.totalPositive} kr");
                    Console.WriteLine($"Summan av utgifter: {Math.Abs(summary.totalNegative)} kr");
                    Console.WriteLine($"Antal transaktioner: {summary.totalTransactions}");
                    break;

                case "11":
                    budget.SaveToFile();
                    break;

                case "12":
                    budget.LoadFromFile();
                    break;



                case "0":
                    isOn = false;
                    break;

                default:
                    Console.WriteLine("Ogiltigt val.");
                    break;
            }

            return isOn;
        }
    }
}
