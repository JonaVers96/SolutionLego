using System;
using LegoBL.Managers;
using LegoFactory;

namespace LegoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World! Het is Jonas Verstraeten hier.");
            
            // 1. Configuratie (Pas aan naar jouw database!)
            string connectionString = @"Data Source=justme;Initial Catalog=LegoDB;Integrated Security=True;Trust Server Certificate=True";
            string bestandspad = @"C:\data\lego_sets.csv";
            //string bestandspad = @"C:\data\lego.txt";
            string logBestand = @"C:\data\Lego\foutenlog.txt";
            
            try 
            {
                // 2. Factory aanroepen
                LegoManager manager = ManagerFactory.CreateManager(connectionString);
                manager.ImporteerLegoSets(bestandspad);
                // 3. Acties uitvoeren
                // manager.VoorbeeldActie();
                
                Console.WriteLine("\nKlaar!");
            }
            catch(Exception ex) 
            {
                Console.WriteLine($"\nFOUT: Er is een probleem opgetreden:");
                Console.WriteLine(ex.Message);
            }

            
            Console.WriteLine("\nDruk op een toets om af te sluiten...");
            Console.ReadKey();
        }
    }
}
