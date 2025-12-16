using System;

// Meny för allt som har med att följa auktioner att göra
public class FollowAuctionMenu
{

    // Service som hanterar logiken för att följa auktioner
    private readonly FollowAuctionService _followAuctionService;

    // Konstruktor som tar emot FollowAuctionService
    public FollowAuctionMenu(FollowAuctionService followAuctionService)
    {
        // Sparar servicen så den kan användas i hela klassen
        _followAuctionService = followAuctionService;
    }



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
                FollowAuction();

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



    // Metod för att följa en auktion
    private void FollowAuction()
    {
        // Kontrollerar att någon är inloggad
        if (LoginCheck.CurrentUser == null)
        {
            Console.WriteLine("Du måste vara inloggad för att följa auktioner.");
            Console.ReadLine();
            return;
        }

        // Frågar efter AuctionId
        Console.Write("Ange AuctionId att följa: ");
        int auctionId = int.Parse(Console.ReadLine());

        // Anropar service för att följa auktionen
        _followAuctionService.FollowAuction(LoginCheck.CurrentUser.Id, auctionId);

        Console.WriteLine("Auktionen följs nu.");
        Console.ReadLine();
    }
}
