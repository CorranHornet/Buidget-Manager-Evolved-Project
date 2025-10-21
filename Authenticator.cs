using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;



namespace Personal_Budget_Tracker
{
    public class Authenticator
    {
        private User savedUser;
        private string filename = "user.json";


        public void Register()
        {
            Console.Write("Ange användarnamn: ");
            string username = Console.ReadLine();
            Console.Write("Ange lösenord: ");
            string password = Console.ReadLine();

            savedUser = new User { Username = username, Password = password };

            string json = JsonSerializer.Serialize(savedUser, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filename, json);
            Console.WriteLine("Användare registrerad!");
        }



    }
}
