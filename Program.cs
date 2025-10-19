namespace Personal_Budget_Tracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MenuManager menu = new MenuManager(); //skapar objektet menu 
            bool isOn = true;// ser till så att do while loopen pågår så länge användaren inte väljer avsluta, då ändras värdet till false
            do               // och loopen avslutas och därmed även programmet
            {
                isOn = menu.Welcomescreen(isOn);
            } while (isOn == true);
            Console.WriteLine("Hello, World!");
        }
    }
}
