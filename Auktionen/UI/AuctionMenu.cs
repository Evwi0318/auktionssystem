using System;

// Meny för allt som har med auktioner att göra
public class AuctionMenu
{
    public void Show()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== AUKTIONS-MENY ===");
            Console.WriteLine("1. Visa alla auktioner");
            Console.WriteLine("2. Visa aktiva auktioner");
            Console.WriteLine("3. Skapa auktion");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {


            }
            else if (choice == "2")
            {


            }
            else if (choice == "3")
            {

            }
            else if (choice == "0")
            {
                return;
            }
            else
            {
                Console.WriteLine("Felaktigt val, tryck Enter...");
                Console.ReadLine();
            }
        }
    }
}
