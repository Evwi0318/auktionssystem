using System;                       // Behövs för Console och grundläggande typer
using System.Collections.Generic;   // Behövs för List<Auction> och List<Bid>

// Meny för allt som har med budgivning att göra
public class BidMenu
{
    // Service som håller reglerna för budgivning
    private readonly BidService _bidService;

    // Service som hämtar information om auktioner
    private readonly AuctionService _auctionService;

    // Konstruktorn – körs när BidMenu skapas
    public BidMenu()
    {
        // Skapar en ny databaskoppling
        DbConnection dbConnection = new DbConnection();

        // Skapar ett BidRepository och skickar in databaskopplingen
        BidRepository bidRepository = new BidRepository(dbConnection);

        // Skapar BidService och skickar in BidRepository
        _bidService = new BidService(bidRepository);

        // Skapar ett AuctionRepository för att kunna hämta auktioner
        AuctionRepository auctionRepository = new AuctionRepository(dbConnection);

        // Skapar AuctionService och skickar in AuctionRepository
        _auctionService = new AuctionService(auctionRepository);
    }

    // Visar menyn i en loop
    public void Show()
    {
        while (true) // Gör att menyn visas igen efter varje val
        {
            Console.Clear(); // Rensar skärmen
            Console.WriteLine("=== BUD-MENY ===");
            
            // Visar inloggningsstatus under rubriken
            if (LoginCheck.CurrentUser != null)
            {
                Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
            }
            else
            {
                Console.WriteLine("Ej inloggad");
            }
            Console.WriteLine();
            
            Console.WriteLine("1. Lägg bud");
            Console.WriteLine("2. Visa budhistorik för auktion");
            Console.WriteLine("3. Visa högsta bud");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            // Läser användarens val, om användaren bara trycker Enter får vi en tom sträng
            string choice = Console.ReadLine() ?? string.Empty; // Läser användarens val

            if (choice == "1")
            {
                // Anropar metoden som hanterar att lägga ett bud
                PlaceBid();
            }
            else if (choice == "2")
            {

            }
            else if (choice == "3")
            {

            }
            else if (choice == "0")
            {
                return; // Går tillbaka till huvudmenyn
            }
            else
            {
                Console.WriteLine("Fel val, tryck Enter...");
                Console.ReadLine(); // Pausar
            }
        }
    }

    // Metod som låter användaren starta budgivning på en auktion
    private void PlaceBid()
    {
        // Rensar skärmen så vi får en tydlig vy för budgivning
        Console.Clear();

        // Kontrollerar att någon användare är inloggad innan vi tillåter bud
        if (LoginCheck.CurrentUser == null)
        {
            // Meddelar användaren att inloggning krävs för att lägga bud
            Console.WriteLine("Du måste vara inloggad för att lägga bud.");
            // Väntar på att användaren trycker Enter så att meddelandet hinner läsas
            Console.ReadLine();
            // Avslutar metoden om ingen är inloggad
            return;
        }

        // Hämtar alla aktiva auktioner som det går att lägga bud på
        List<Auction> activeAuctions = _auctionService.GetActiveAuctions();

        // Kontrollerar om det finns några aktiva auktioner överhuvudtaget
        if (activeAuctions.Count == 0)
        {
            // Informerar användaren om att det inte finns något att bjuda på
            Console.WriteLine("Det finns inga aktiva auktioner att lägga bud på just nu.");
            // Väntar på Enter innan vi går tillbaka
            Console.ReadLine();
            // Avslutar metoden om inga aktiva auktioner hittas
            return;
        }

        // Skriver ut rubrik för budgivningsvyn
        Console.WriteLine("=== AKTIVA AUKTIONER FÖR BUD ===");

        // Visar inloggningsstatus under rubriken
        if (LoginCheck.CurrentUser != null)
        {
            // Visar vilket användarnamn som är inloggat
            Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        }
        else
        {
            // Visar att ingen är inloggad (ska egentligen inte hända här eftersom vi kollade ovan)
            Console.WriteLine("Ej inloggad");
        }
        // Skriver ut en tom rad för att skapa mellanrum
        Console.WriteLine();

    }
}
