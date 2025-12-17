using System;

// Meny för allt som har med auktioner att göra
public class AuctionMenu
{

    // Service som hanterar regler/logik för användare
    private readonly AuctionService _auctionService;

    // Konstruktorn – körs när UserMenu skapas
    // Här skapar vi UserService och ger den ett UserRepository som pratar med databasen
    public AuctionMenu()
    {
        _auctionService = new AuctionService(new AuctionRepository(new DbConnection()));
    }
    public void Show()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== AUKTIONS-MENY ===");
            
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
            
            Console.WriteLine("1. Visa alla auktioner");
            Console.WriteLine("2. Visa aktiva auktioner");
            Console.WriteLine("3. Skapa auktion");
            Console.WriteLine("4. Visa mina auktioner");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            // Läser användarens val, om användaren bara trycker Enter får vi en tom sträng
            string choice = Console.ReadLine() ?? string.Empty;

            if (choice == "1")
            {
                ShowAllAuctions();


            }
            else if (choice == "2")
            {
                ShowActiveAuctions();


            }
            else if (choice == "3")
            {
                CreateAuction();

            }
            else if (choice == "4")
            {
                ShowMyAuctions();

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



    // Visar alla auktioner som den inloggade användaren har skapat
    private void ShowMyAuctions()
    {
        if (LoginCheck.CurrentUser == null)
        {
            Console.WriteLine("Du måste vara inloggad.");
            Console.ReadLine();
            return;
        }

        // Rensar skärmen när användaren valt att visa sina auktioner
        Console.Clear();

        var auctions = _auctionService.GetAuctionsCreatedByUser(LoginCheck.CurrentUser.Id);

        foreach (var auction in auctions)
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

        Console.ReadLine();
    }


    // Visar alla auktioner i databasen
    private void ShowAllAuctions()
    {
        List<Auction> auctions = _auctionService.GetAllAuctions();

        Console.Clear();
        Console.WriteLine("Alla auktioner:");
        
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

        foreach (var auction in auctions)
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

        Console.WriteLine("\nTryck Enter...");
        Console.ReadLine();
    }


    // Visar alla aktiva (ej stängda) auktioner
    private void ShowActiveAuctions()
    {
        List<Auction> auctions = _auctionService.GetActiveAuctions();

        Console.Clear();
        Console.WriteLine("Aktiva auktioner:");
        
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

        foreach (var auction in auctions)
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

        Console.WriteLine("\nTryck Enter...");
        Console.ReadLine();
    }


    // Skapar en ny auktion (kräver inloggning)
    private void CreateAuction()
    {
        // Kontroll: måste vara inloggad
        if (LoginCheck.CurrentUser == null)
        {
            Console.WriteLine("Du måste vara inloggad för att skapa en auktion.");
            Console.ReadLine();
            return;
        }

        // Läser in titel och ser till att den inte är tom
        string title;
        do
        {
            Console.Write("Titel: ");
            title = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Titel får inte vara tom. Försök igen.");
            }
        } while (string.IsNullOrWhiteSpace(title));

        // Läser in beskrivning och ser till att den inte är tom
        string description;
        do
        {
            Console.Write("Beskrivning: ");
            description = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(description))
            {
                Console.WriteLine("Beskrivning får inte vara tom. Försök igen.");
            }
        } while (string.IsNullOrWhiteSpace(description));

        // Läser in minimibud och använder TryParse för att undvika fel
        int minimumBid;
        while (true)
        {
            Console.Write("Minimibud: ");
            string input = Console.ReadLine() ?? string.Empty;

            if (!int.TryParse(input, out minimumBid) || minimumBid <= 0)
            {
                Console.WriteLine("Ogiltigt minimibud. Skriv in ett positivt heltal.");
            }
            else
            {
                break; // Vi har ett giltigt värde
            }
        }

        // Skapar auktionen via service
        _auctionService.CreateAuction(
            LoginCheck.CurrentUser.Id,
            title,
            description,
            minimumBid
        );

        Console.WriteLine("Auktion skapad!");
        Console.ReadLine();
    }



}
