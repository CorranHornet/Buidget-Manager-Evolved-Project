using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Personal_Budget_Tracker
{
    public class BudgetManager
    {
        // Lista som lagrar alla transaktioner
        private List<Transaction> newList = new List<Transaction>();

        // En enkel räknare för att ge varje transaktion ett unikt ID
        private int nextId = 1;

        private string filename = "transactions.json";

        // Metod för att lägga till en transaktion
        public void AddTransaction()
        {
            Transaction newTransaction = new Transaction();
            newTransaction.Id = nextId++;

            // Fråga användaren om beskrivning
            Console.WriteLine("Beskrivning:");
            newTransaction.Description = Console.ReadLine();

            // Inmatning av belopp och validering
            Console.WriteLine("Belopp (positivt för inkomst, negativt för utgift):");
            decimal amount;
            while (!decimal.TryParse(Console.ReadLine(), out amount))
            {
                Console.WriteLine("Ogiltig inmatning. Skriv in ett giltigt tal:");
            }
            newTransaction.Amount = amount;

            // Fråga användaren om kategori
            Console.WriteLine("Kategori:");
            newTransaction.Category = Console.ReadLine();

            // Välj om datum ska anges manuellt eller sättas automatiskt
            Console.WriteLine("y för att skriva in datum själv annars Enter för att få dagens datum");
            string AddDate = Console.ReadLine();
            if (string.IsNullOrEmpty(AddDate))
            {
                Console.WriteLine("added date automatically");
                newTransaction.Date = DateOnly.FromDateTime(DateTime.Now);
            }
            else
            {
                Console.WriteLine("Skriv in datum (ÅÅÅÅ-MM-DD)");
                newTransaction.Date = DateOnly.Parse(Console.ReadLine());
            }

            // Lägg till transaktionen i listan
            newList.Add(newTransaction);
        }

        // Metod för att visa alla transaktioner
        public void ShowAll()
        {
            if (newList.Count == 0)
            {
                Console.WriteLine("Inga transaktioner att visa.");
                return;
            }

            foreach (var transaction in newList)
            {
                // Använder metod i Transaction-klassen för att visa information
                transaction.ShowInfo();
            }
        }

        // Metod för att beräkna balans
        public decimal CalculateBalance()
        {
            decimal total = 0;

            // Summerar alla belopp i listan
            foreach (var transaction in newList)
            {
                total += transaction.Amount;
            }

            return total;
        }

        // Enkel metod för att visa transaktioner inför borttagning
        public void DeleteTransaction()
        {
            Console.WriteLine("Ange Id att ta bort");
            ShowAll();
        }

        // Metod som summerar positiva och negativa belopp
        public (decimal totalNegative, decimal totalPositive, decimal totalTransactions) sumOfnegative()
        {
            // Summerar utgifter (negativa belopp)
            decimal totalNegative = newList.Where(t => t.Amount < 0).Sum(t => t.Amount);

            // Summerar inkomster (positiva belopp)
            decimal totalPositive = newList.Where(t => t.Amount >= 0).Sum(t => t.Amount);

            // Räknar totalt antal transaktioner
            int totalTransactions = newList.Count();

            return (totalNegative, totalPositive, totalTransactions);
        }

        // Enkel filterfunktion med funktionell implementation
        public void Filter(string criteria)
        {
            if (newList.Count == 0)
            {
                Console.WriteLine("Det finns inga transaktioner att filtrera.");
                return;
            }

            if (criteria == "category")
            {
                Console.Write("Ange kategori att filtrera på: ");
                string filterCategory = Console.ReadLine()?.Trim().ToLower();

                var filtered = newList
                    .Where(t => t.Category != null && t.Category.ToLower() == filterCategory)
                    .ToList();

                if (filtered.Count == 0)
                {
                    Console.WriteLine("Inga transaktioner hittades med den kategorin.");
                }
                else
                {
                    Console.WriteLine($"\nFiltrerade transaktioner (kategori: {filterCategory}):");
                    foreach (var transaction in filtered)
                    {
                        transaction.ShowInfo();
                    }
                }
            }
            else if (criteria == "date")
            {
                Console.Write("Ange datum att filtrera på (ÅÅÅÅ-MM-DD): ");
                if (DateOnly.TryParse(Console.ReadLine(), out DateOnly filterDate))
                {
                    var filtered = newList
                        .Where(t => t.Date == filterDate)
                        .ToList();

                    if (filtered.Count == 0)
                    {
                        Console.WriteLine("Inga transaktioner hittades för det datumet.");
                    }
                    else
                    {
                        Console.WriteLine($"\nFiltrerade transaktioner (datum: {filterDate}):");
                        foreach (var transaction in filtered)
                        {
                            transaction.ShowInfo();
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Ogiltigt datumformat.");
                }
            }
        }

        // Enkel sorteringsfunktion med funktionell implementation
        public void Sort(string criteria)
        {
            if (newList.Count == 0)
            {
                Console.WriteLine("Det finns inga transaktioner att sortera.");
                return;
            }

            if (criteria == "category")
            {
                Console.WriteLine("Sorterar efter kategori (A-Ö).");
                newList = newList.OrderBy(t => t.Category).ToList();
                ShowAll();
            }
            else if (criteria == "date")
            {
                Console.WriteLine("Vill du sortera efter datum:");
                Console.WriteLine("1. Äldsta först");
                Console.WriteLine("2. Nyaste först");

                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    newList = newList.OrderBy(t => t.Date).ToList();
                }
                else if (choice == "2")
                {
                    newList = newList.OrderByDescending(t => t.Date).ToList();
                }
                else
                {
                    Console.WriteLine("Ogiltigt val. Sortering avbruten.");
                    return;
                }

                ShowAll();
            }
        }
        public void SaveToFile()
        {   // Nedan konverteras newList (List<Transaction> som finns i minnet) 
            // till en JSON-sträng, vilket är en textbaserad representation av listans objekt.
            // Denna sträng kan sedan sparas i en fil och läsas in igen senare.
            string json = JsonSerializer.Serialize(newList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("transactions.json", json);
            Console.WriteLine("Data sparad till fil.");
        }

        public void LoadFromFile()
        {
            if (File.Exists(filename))
            {
                // Läser hela JSON-strängen från filen
                string json = File.ReadAllText(filename);

                // Konverterar JSON-strängen tillbaka till en lista av Transaction-objekt
                newList = JsonSerializer.Deserialize<List<Transaction>>(json) ?? new List<Transaction>();

                // Uppdaterar nästa lediga ID för nya transaktioner baserat på det högsta ID:t i listan
                nextId = newList.Any() ? newList.Max(t => t.Id) + 1 : 1;

                Console.WriteLine("Data läst in från fil.");
            }
            else
            {
                // Filen finns inte - inga sparade data
                Console.WriteLine("Ingen sparad data hittades.");
            }
        }

        // Metod för att ta bort en transaktion baserat på ID, utan FindIndex
        public void MyDeleteTransaction()
        {
            if (newList.Count == 0)
            {
                Console.WriteLine("Inga transaktioner att ta bort.");
                return;
            }

            Console.WriteLine("Ange Id att ta bort:");
            ShowAll();

            // Läs in ID att ta bort
            bool parsed = int.TryParse(Console.ReadLine(), out int removeId);
            if (!parsed)
            {
                Console.WriteLine("Ogiltig ID inmatning.");
                return;
            }

            int index = -1;
            // Leta efter transaktion med angivet ID
            for (int i = 0; i < newList.Count; i++)
            {
                if (newList[i].Id == removeId)
                {
                    index = i;
                    Console.WriteLine($"Match vid index {index}, Id: {newList[i].Id}");
                    break;
                }
            }

            if (index == -1)
            {
                Console.WriteLine("Ingen transaktion med det angivna ID:t hittades.");
                return;
            }

            // Ta bort transaktionen från listan
            newList.RemoveAt(index);

            Console.WriteLine("Transaktion borttagen. Kvarvarande transaktioner:");
            ShowAll();
        }
    }
}
