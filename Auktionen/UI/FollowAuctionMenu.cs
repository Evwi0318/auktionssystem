using System;

// Meny för allt som har med att följa auktioner att göra
public class FollowAuctionMenu
{
    // Visar menyn i en loop
    public void Show()
    {
        while (true)   // Gör så att menyn kommer tillbaka efter varje val
        {
            Console.Clear(); // Rensar skärmen
            Console.WriteLine("=== FÖLJ AUKTIONER ===");
            Console.WriteLine("1. Följ en auktion");
            Console.WriteLine("2. Visa mina följda auktioner");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            string choice = Console.ReadLine(); // Läser användarens val

            if (choice == "1")
            {

            }
            else if (choice == "2")
            {

            }
            else if (choice == "0")
            {
                return; // Går tillbaka till huvudmenyn
            }
            else
            {
                Console.WriteLine("Felaktigt val, tryck Enter...");
                Console.ReadLine(); // Pausar
            }
        }
    }
}
