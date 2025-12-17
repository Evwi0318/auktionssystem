using System;

// Meny för allt som har med att följa auktioner att göra
public class FollowAuctionMenu
{

    // Service som hanterar logiken för att följa auktioner
    private readonly FollowAuctionService _followAuctionService;


    private readonly AuctionService _auctionService;

    // Konstruktor som tar emot FollowAuctionService
    public FollowAuctionMenu(FollowAuctionService followAuctionService, AuctionService auctionService)
    {
        // Sparar servicen så den kan användas i hela klassen
        _followAuctionService = followAuctionService;

        // Sparar AuctionService
        _auctionService = auctionService;
    }



    // Visar menyn i en loop
    public void Show()
    {
        while (true)   // Gör så att menyn kommer tillbaka efter varje val
        {
            Console.Clear(); // Rensar skärmen
            Console.WriteLine("=== FÖLJ AUKTIONER ===");
            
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
            
            Console.WriteLine("1. Följ en auktion");
            Console.WriteLine("2. Visa mina följda auktioner");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            // Läser användarens val, om användaren bara trycker Enter får vi en tom sträng
            string choice = Console.ReadLine() ?? string.Empty; // Läser användarens val

            if (choice == "1")
            {
                FollowAuction();

            }
            else if (choice == "2")
            {
                ShowFollowedAuctions();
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

        // Rensar skärmen när användaren valt att följa en auktion
        Console.Clear();

        // Hämtar alla aktiva auktioner
        List<Auction> activeAuctions = _auctionService.GetActiveAuctions();

        // Kontrollerar om det finns några aktiva auktioner
        if (activeAuctions.Count == 0)
        {
            Console.WriteLine("Det finns inga aktiva auktioner just nu.");
            Console.ReadLine();
            return;
        }

        // Visar alla aktiva auktioner
        Console.WriteLine("=== AKTIVA AUKTIONER ===");
        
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
        
        foreach (Auction auction in activeAuctions)
        {
            // Räknar ut hur många dagar som är kvar tills auktionen slutar
            int daysLeft = (int)Math.Ceiling((auction.EndDate - DateTime.Now).TotalDays);
            if (daysLeft < 0) daysLeft = 0; // Visar aldrig negativa dagar

            // Skriver ut information rad för rad så det blir lättläst
            Console.WriteLine($"ID: {auction.Id} | {auction.Title}");
            Console.WriteLine($"Beskrivning | {auction.Description}");
            Console.WriteLine($"MinstaBud  | {auction.MinimumBid} kr");
            Console.WriteLine($"Publicerad | {auction.StartDate:yyyy-MM-dd HH:mm}");
            Console.WriteLine($"Slutar     | {auction.EndDate:yyyy-MM-dd HH:mm} (Dagar kvar: {daysLeft})");
            Console.WriteLine(); // Tom rad mellan auktioner
        }


        // Frågar efter AuctionId
        int auctionId;
        while (true)
        {
            Console.Write("Ange AuctionId att följa: ");
            string input = Console.ReadLine() ?? string.Empty;

            if (!int.TryParse(input, out auctionId) || auctionId <= 0)
            {
                Console.WriteLine("Ogiltigt AuctionId. Skriv in ett positivt heltal.");
            }
            else
            {
                break; // Vi har ett giltigt värde
            }
        }

        // Anropar service för att följa auktionen
        _followAuctionService.FollowAuction(LoginCheck.CurrentUser.Id, auctionId);

        Console.WriteLine("Auktionen följs nu.");
        Console.ReadLine();
    }


    // Metod för att visa alla auktioner som den inloggade användaren följer
    private void ShowFollowedAuctions()
    {
        // Kontrollerar att någon är inloggad
        if (LoginCheck.CurrentUser == null)
        {
            Console.WriteLine("Du måste vara inloggad för att visa följda auktioner.");
            Console.ReadLine();
            return;
        }

        // Hämtar alla relationer där den inloggade användaren följer auktioner
        List<FollowAuction> followedRelations =
            _followAuctionService.GetFollowedAuctionsForUser(LoginCheck.CurrentUser.Id);

        // Kontrollerar om användaren följer några auktioner
        if (followedRelations.Count == 0)
        {
            Console.WriteLine("Du följer inga auktioner just nu.");
            Console.ReadLine();
            return;
        }

        // Hämtar alla auktioner så vi kan matcha mot AuctionId i FollowAuction
        List<Auction> allAuctions = _auctionService.GetAllAuctions();

       Console.Clear();
        Console.WriteLine("=== DINA FÖLJDA AUKTIONER ===");
        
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

        // Loopar igenom alla följda relationer och letar upp motsvarande auktion
        foreach (FollowAuction relation in followedRelations)
        {
            Auction matchingAuction = null;

            // Letar upp den auktion som har samma Id som relationens AuctionId
            foreach (Auction auction in allAuctions)
            {
                if (auction.Id == relation.AuctionId)
                {
                    matchingAuction = auction;
                    break;
                }
            }

            // Om vi hittar en matchande auktion så skriver vi ut den på samma sätt
            // som i FollowAuction-metoden för aktiva auktioner
            if (matchingAuction != null)
            {
                // Räknar ut hur många dagar som är kvar tills auktionen slutar
                int daysLeft = (int)Math.Ceiling((matchingAuction.EndDate - DateTime.Now).TotalDays);
                if (daysLeft < 0) daysLeft = 0; // Visar aldrig negativa dagar

                // Skriver ut information rad för rad så det blir lättläst
                Console.WriteLine($"ID: {matchingAuction.Id} | {matchingAuction.Title}");
                Console.WriteLine($"Beskrivning | {matchingAuction.Description}");
                Console.WriteLine($"MinstaBud  | {matchingAuction.MinimumBid} kr");
                Console.WriteLine($"Publicerad | {matchingAuction.StartDate:yyyy-MM-dd HH:mm}");
                Console.WriteLine($"Slutar     | {matchingAuction.EndDate:yyyy-MM-dd HH:mm} (Dagar kvar: {daysLeft})");
                Console.WriteLine(); // Tom rad mellan auktioner
            }
        }

        Console.ReadLine();
    }
}
