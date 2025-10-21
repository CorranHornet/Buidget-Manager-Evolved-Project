using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Personal_Budget_Tracker
{
    public static class InputValidator
    {
        // Metod som kontrollerar om den inmatade strängen kan tolkas som ett decimaltal.
        // Tar in strängen "input" och försöker omvandla den till ett decimal-värde via decimal.TryParse.
        // Returnerar true om omvandlingen lyckas och sätter då "value" till det omvandlade värdet.
        // Returnerar false om omvandlingen misslyckas och sätter då "value" till 0.
        public static bool TryParseDecimal (string input, out decimal value)
        {
            return decimal.TryParse(input, out value);
        }
        // Metod som kontrollerar om den inmatade strängen kan tolkas som ett datum.
        // Tar in strängen "input" och försöker omvandla den till ett DateOnly-värde via DateOnly.TryParse.
        // Returnerar true om omvandlingen lyckas och sätter då "date" till det omvandlade datumet.
        // Returnerar false om omvandlingen misslyckas och sätter då "date" till default-värdet (0001-01-01).
        public static bool TryParseDate (string input, out DateOnly date )
        {
            return DateOnly.TryParse(input, out date);
        }
    }
}
