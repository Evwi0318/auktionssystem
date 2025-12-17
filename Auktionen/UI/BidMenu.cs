using System;                       // Behövs för Console och grundläggande typer
using System.Collections.Generic;   // Behövs för List<Auction> och List<Bid>
using System.Linq;                  // Behövs för OrderByDescending

// Meny för allt som har med budgivning att göra
public class BidMenu
{
    // Service som håller reglerna för budgivning
    private readonly BidService _bidService;

    // Service som hämtar information om auktioner
    private readonly AuctionService _auctionService;

    // Service som hämtar information om användare
    private readonly UserService _userService;

    // Service som hanterar notiser
    private readonly NotificationService? _notificationService;

    // Konstruktorn – körs när BidMenu skapas
    public BidMenu()
    {
        // Skapar en ny databaskoppling
        DbConnection dbConnection = new DbConnection();

        // Skapar ett BidRepository och skickar in databaskopplingen
        BidRepository bidRepository = new BidRepository(dbConnection);

        // Skapar ett AuctionRepository för att kunna hämta auktioner
        AuctionRepository auctionRepository = new AuctionRepository(dbConnection);

        // Skapar AuctionService och skickar in AuctionRepository
        _auctionService = new AuctionService(auctionRepository);

        // Skapar ett UserRepository för att kunna hämta användare
        UserRepository userRepository = new UserRepository(dbConnection);

        // Skapar UserService och skickar in UserRepository
        _userService = new UserService(userRepository);

        // Skapar ett NotificationRepository för att kunna hantera notiser
        NotificationRepository notificationRepository = new NotificationRepository(dbConnection);

        // Skapar NotificationService och skickar in NotificationRepository och UserService
        _notificationService = new NotificationService(notificationRepository, _userService);

        // Skapar BidService och skickar in BidRepository, NotificationService och AuctionService
        _bidService = new BidService(bidRepository, _notificationService, _auctionService);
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
                // Anropar metoden som visar budhistorik för en auktion
                ShowBidHistory();
            }
            else if (choice == "3")
            {
                // Anropar metoden som visar högsta bud för en auktion
                ShowHighestBid();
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

        // Loopar igenom alla aktiva auktioner och visar dem snyggt
        foreach (Auction auction in activeAuctions)
        {
            // Beräknar skillnaden i dagar mellan slutdatum och nuvarande tid
            int daysLeft = (int)Math.Ceiling((auction.EndDate - DateTime.Now).TotalDays);
            // Ser till att vi aldrig visar negativa dagar (om auktionen redan är stängd)
            if (daysLeft < 0) daysLeft = 0;

            // Skriver ut Id och titel på auktionen
            Console.WriteLine($"ID: {auction.Id} | {auction.Title}");
            // Skriver ut beskrivningen av auktionen
            Console.WriteLine($"Beskrivning | {auction.Description}");
            // Skriver ut minsta bud som auktionen accepterar
            Console.WriteLine($"MinstaBud  | {auction.MinimumBid} kr");
            // Skriver ut när auktionen publicerades
            Console.WriteLine($"Publicerad | {auction.StartDate:yyyy-MM-dd HH:mm}");
            // Skriver ut när auktionen slutar och hur många dagar som är kvar
            Console.WriteLine($"Slutar     | {auction.EndDate:yyyy-MM-dd HH:mm} (Dagar kvar: {daysLeft})");
            // Skriver ut en tom rad för att separera auktionerna visuellt
            Console.WriteLine();
        }

        // Variabel som kommer hålla Id för auktionen användaren vill bjuda på
        int auctionId;
        // Variabel som kommer hålla referensen till den valda auktionen
        Auction selectedAuction = null;

        // Loop som körs tills användaren har skrivit in ett giltigt AuctionId
        while (true)
        {
            // Ber användaren skriva in Id för auktionen som de vill lägga bud på
            Console.Write("Ange AuctionId att lägga bud på: ");
            // Läser in text från användaren (eller tom sträng om det blir null)
            string input = Console.ReadLine() ?? string.Empty;

            // Försöker göra om texten till ett heltal
            if (!int.TryParse(input, out auctionId))
            {
                // Om konverteringen misslyckas informerar vi användaren
                Console.WriteLine("Ogiltigt värde. Skriv in ett heltal för AuctionId.");
                // Går vidare till nästa varv i loopen
                continue;
            }

            // Sätter en bool som markerar om vi hittat en matchande auktion
            bool found = false;

            // Går igenom alla aktiva auktioner
            foreach (Auction auction in activeAuctions)
            {
                // Kontrollerar om auktionens Id matchar det som användaren skrev in
                if (auction.Id == auctionId)
                {
                    // Sparar referensen till den valda auktionen
                    selectedAuction = auction;
                    // Markerar att vi hittat en auktion
                    found = true;
                    // Avbryter loopen eftersom vi inte behöver leta mer
                    break;
                }
            }

            // Om vi hittade en auktion med det Id:t
            if (found && selectedAuction != null)
            {
                // Avbryter while-loopen eftersom vi nu har en giltig auktion
                break;
            }

            // Om vi inte hittade någon auktion med det angivna Id:t
            Console.WriteLine("Det finns ingen aktiv auktion med det Id:t. Försök igen.");
        }

        // Hämtar det högsta budet för den valda auktionen (kan vara null om inga bud finns)
        Bid? highestBid = _bidService.GetHighestBid(selectedAuction.Id);

        // Kollar om den inloggade användaren redan har lagt bud på den här auktionen
        bool userHasBid = _bidService.UserHasBid(LoginCheck.CurrentUser.Id, selectedAuction.Id);

        // Skriver ut en tom rad för tydlighet
        Console.WriteLine();

        // Om det inte finns något bud ännu
        if (highestBid == null)
        {
            // Informerar att det inte finns några bud
            Console.WriteLine("Det finns inga bud på den här auktionen ännu.");
            // Visar vilket minsta bud som gäller
            Console.WriteLine($"Minsta bud är: {selectedAuction.MinimumBid} kr");
        }
        else
        {
            // Visar nuvarande högsta bud på auktionen
            Console.WriteLine($"Nuvarande högsta bud är: {highestBid.Amount} kr");
        }

        // Om användaren har lagt bud tidigare och just nu inte har högsta budet
        if (userHasBid && highestBid != null && highestBid.UserId != LoginCheck.CurrentUser.Id)
        {
            // Informerar användaren om att de har blivit överbjudna
            Console.WriteLine("OBS! Du har blivit överbjuden på den här auktionen.");
        }
        // Om användaren just nu har det högsta budet
        else if (highestBid != null && highestBid.UserId == LoginCheck.CurrentUser.Id)
        {
            // Berättar att användaren redan leder budgivningen
            Console.WriteLine("Du har redan det högsta budet på den här auktionen.");
        }

        // Sätter minsta tillåtna bud till auktionens MinimumBid som start
        int minimumAllowedBid = selectedAuction.MinimumBid;

        // Om det finns ett högsta bud och det är högre än MinimumBid
        if (highestBid != null && highestBid.Amount >= minimumAllowedBid)
        {
            // Sätter minsta tillåtna bud till ett steg över högsta budet
            minimumAllowedBid = highestBid.Amount + 1;
        }

        // Variabel som kommer hålla användarens budbelopp
        int bidAmount;

        // Loop som ser till att användaren skriver in ett giltigt bud
        while (true)
        {
            // Ber användaren skriva in sitt bud och visar minsta tillåtna belopp
            Console.Write($"Ange ditt bud (minst {minimumAllowedBid} kr): ");
            // Läser in text från användaren
            string input = Console.ReadLine() ?? string.Empty;

            // Försöker göra om texten till ett heltal
            if (!int.TryParse(input, out bidAmount))
            {
                // Meddelar att inmatningen inte var ett giltigt tal
                Console.WriteLine("Ogiltigt värde. Skriv in ett heltal.");
                // Fortsätter loopen för att be om ett nytt värde
                continue;
            }

            // Kontrollerar att budet inte är lägre än minsta tillåtna bud
            if (bidAmount < minimumAllowedBid)
            {
                // Meddelar att budet är för lågt
                Console.WriteLine("Budet är för lågt. Försök igen med ett högre belopp.");
                // Fortsätter loopen för att be om ett nytt värde
                continue;
            }

            // Om vi kommer hit har vi ett giltigt budbelopp
            break;
        }

        // Anropar BidService för att spara budet i databasen
        _bidService.PlaceBid(LoginCheck.CurrentUser.Id, selectedAuction.Id, bidAmount);
        
        // Tar bort eventuella notiser för denna användare och auktion när de lägger ett nytt bud
        if (_notificationService != null)
        {
            // Tar bort notiser för användaren på denna auktion
            _notificationService.RemoveNotificationByUserAndAuction(LoginCheck.CurrentUser.Id, selectedAuction.Id);
        }

        // Bekräftar för användaren att budet har registrerats
        Console.WriteLine($"Ditt bud på {bidAmount} kr har registrerats.");

        // Väntar på att användaren trycker Enter innan vi går tillbaka till menyn
        Console.ReadLine();

    }


    

    // Metod som visar högsta budet för en vald auktion
    private void ShowHighestBid()
    {
        // Rensar skärmen så vi får en tydlig vy
        Console.Clear();

        // Hämtar alla auktioner från databasen
        List<Auction> allAuctions = _auctionService.GetAllAuctions();

        // Kontrollerar om det finns några auktioner överhuvudtaget
        if (allAuctions.Count == 0)
        {
            // Informerar användaren om att det inte finns några auktioner
            Console.WriteLine("Det finns inga auktioner i systemet.");
            // Väntar på Enter innan vi går tillbaka
            Console.ReadLine();
            // Avslutar metoden om inga auktioner hittas
            return;
        }

        // Skriver ut rubrik för vyn
        Console.WriteLine("=== VISA HÖGSTA BUD ===");

        // Visar inloggningsstatus under rubriken
        if (LoginCheck.CurrentUser != null)
        {
            // Visar vilket användarnamn som är inloggat
            Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        }
        else
        {
            // Visar att ingen är inloggad
            Console.WriteLine("Ej inloggad");
        }
        // Skriver ut en tom rad för att skapa mellanrum
        Console.WriteLine();

        // Loopar igenom alla auktioner och visar dem snyggt
        foreach (Auction auction in allAuctions)
        {
            // Beräknar skillnaden i dagar mellan slutdatum och nuvarande tid
            int daysLeft = (int)Math.Ceiling((auction.EndDate - DateTime.Now).TotalDays);
            // Ser till att vi aldrig visar negativa dagar (om auktionen redan är stängd)
            if (daysLeft < 0) daysLeft = 0;

            // Skriver ut Id och titel på auktionen
            Console.WriteLine($"ID: {auction.Id} | {auction.Title}");
            // Skriver ut beskrivningen av auktionen
            Console.WriteLine($"Beskrivning | {auction.Description}");
            // Skriver ut minsta bud som auktionen accepterar
            Console.WriteLine($"MinstaBud  | {auction.MinimumBid} kr");
            // Skriver ut när auktionen publicerades
            Console.WriteLine($"Publicerad | {auction.StartDate:yyyy-MM-dd HH:mm}");
            // Skriver ut när auktionen slutar och hur många dagar som är kvar
            Console.WriteLine($"Slutar     | {auction.EndDate:yyyy-MM-dd HH:mm} (Dagar kvar: {daysLeft})");
            // Skriver ut en tom rad för att separera auktionerna visuellt
            Console.WriteLine();
        }

        // Variabel som kommer hålla Id för auktionen användaren vill se högsta bud för
        int auctionId;
        // Variabel som kommer hålla referensen till den valda auktionen
        Auction selectedAuction = null;

        // Loop som körs tills användaren har skrivit in ett giltigt AuctionId
        while (true)
        {
            // Ber användaren skriva in Id för auktionen som de vill se högsta bud för
            Console.Write("Ange AuctionId att visa högsta bud för: ");
            // Läser in text från användaren (eller tom sträng om det blir null)
            string input = Console.ReadLine() ?? string.Empty;

            // Försöker göra om texten till ett heltal
            if (!int.TryParse(input, out auctionId))
            {
                // Om konverteringen misslyckas informerar vi användaren
                Console.WriteLine("Ogiltigt värde. Skriv in ett heltal för AuctionId.");
                // Går vidare till nästa varv i loopen
                continue;
            }

            // Sätter en bool som markerar om vi hittat en matchande auktion
            bool found = false;

            // Går igenom alla auktioner
            foreach (Auction auction in allAuctions)
            {
                // Kontrollerar om auktionens Id matchar det som användaren skrev in
                if (auction.Id == auctionId)
                {
                    // Sparar referensen till den valda auktionen
                    selectedAuction = auction;
                    // Markerar att vi hittat en auktion
                    found = true;
                    // Avbryter loopen eftersom vi inte behöver leta mer
                    break;
                }
            }

            // Om vi hittade en auktion med det Id:t
            if (found && selectedAuction != null)
            {
                // Avbryter while-loopen eftersom vi nu har en giltig auktion
                break;
            }

            // Om vi inte hittade någon auktion med det angivna Id:t
            Console.WriteLine("Det finns ingen auktion med det Id:t. Försök igen.");
        }

        // Rensar skärmen för att visa resultatet tydligt
        Console.Clear();

        // Hämtar det högsta budet för den valda auktionen (kan vara null om inga bud finns)
        Bid? highestBid = _bidService.GetHighestBid(selectedAuction.Id);

        // Skriver ut rubrik för resultatet
        Console.WriteLine("=== HÖGSTA BUD ===");

        // Visar inloggningsstatus under rubriken
        if (LoginCheck.CurrentUser != null)
        {
            // Visar vilket användarnamn som är inloggat
            Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        }
        else
        {
            // Visar att ingen är inloggad
            Console.WriteLine("Ej inloggad");
        }
        // Skriver ut en tom rad för att skapa mellanrum
        Console.WriteLine();

        // Skriver ut information om den valda auktionen
        Console.WriteLine($"Auktion: {selectedAuction.Title}");
        Console.WriteLine($"Auktion ID: {selectedAuction.Id}");
        // Skriver ut en tom rad för att separera
        Console.WriteLine();

        // Om det inte finns något bud ännu
        if (highestBid == null)
        {
            // Informerar att det inte finns några bud
            Console.WriteLine("Det finns inga bud på den här auktionen ännu.");
            // Visar vilket minsta bud som gäller
            Console.WriteLine($"Minsta bud är: {selectedAuction.MinimumBid} kr");
        }
        else
        {
            // Visar högsta budet snyggt
            Console.WriteLine($"Högsta bud: {highestBid.Amount} kr");
            Console.WriteLine($"Bud lades: {highestBid.BidTime:yyyy-MM-dd HH:mm}");
        }

        // Skriver ut en tom rad för tydlighet
        Console.WriteLine();
        // Väntar på att användaren trycker Enter innan vi går tillbaka till menyn
        Console.WriteLine("Tryck Enter för att gå tillbaka...");
        Console.ReadLine();

    }

    // Metod som visar budhistorik för en vald auktion
    private void ShowBidHistory()
    {
        // Rensar skärmen så vi får en tydlig vy
        Console.Clear();

        // Hämtar alla auktioner från databasen
        List<Auction> allAuctions = _auctionService.GetAllAuctions();

        // Kontrollerar om det finns några auktioner överhuvudtaget
        if (allAuctions.Count == 0)
        {
            // Informerar användaren om att det inte finns några auktioner
            Console.WriteLine("Det finns inga auktioner i systemet.");
            // Väntar på Enter innan vi går tillbaka
            Console.ReadLine();
            // Avslutar metoden om inga auktioner hittas
            return;
        }

        // Skriver ut rubrik för vyn
        Console.WriteLine("=== BUDHISTORIK ===");

        // Visar inloggningsstatus under rubriken
        if (LoginCheck.CurrentUser != null)
        {
            // Visar vilket användarnamn som är inloggat
            Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        }
        else
        {
            // Visar att ingen är inloggad
            Console.WriteLine("Ej inloggad");
        }
        // Skriver ut en tom rad för att skapa mellanrum
        Console.WriteLine();

        // Loopar igenom alla auktioner och visar dem snyggt
        foreach (Auction auction in allAuctions)
        {
            // Beräknar skillnaden i dagar mellan slutdatum och nuvarande tid
            int daysLeft = (int)Math.Ceiling((auction.EndDate - DateTime.Now).TotalDays);
            // Ser till att vi aldrig visar negativa dagar (om auktionen redan är stängd)
            if (daysLeft < 0) daysLeft = 0;

            // Skriver ut Id och titel på auktionen
            Console.WriteLine($"ID: {auction.Id} | {auction.Title}");
            // Skriver ut beskrivningen av auktionen
            Console.WriteLine($"Beskrivning | {auction.Description}");
            // Skriver ut minsta bud som auktionen accepterar
            Console.WriteLine($"MinstaBud  | {auction.MinimumBid} kr");
            // Skriver ut när auktionen publicerades
            Console.WriteLine($"Publicerad | {auction.StartDate:yyyy-MM-dd HH:mm}");
            // Skriver ut när auktionen slutar och hur många dagar som är kvar
            Console.WriteLine($"Slutar     | {auction.EndDate:yyyy-MM-dd HH:mm} (Dagar kvar: {daysLeft})");
            // Skriver ut en tom rad för att separera auktionerna visuellt
            Console.WriteLine();
        }

        // Variabel som kommer hålla Id för auktionen användaren vill se budhistorik för
        int auctionId;
        // Variabel som kommer hålla referensen till den valda auktionen
        Auction selectedAuction = null;

        // Loop som körs tills användaren har skrivit in ett giltigt AuctionId
        while (true)
        {
            // Ber användaren skriva in Id för auktionen som de vill se budhistorik för
            Console.Write("Ange AuctionId att visa budhistorik för: ");
            // Läser in text från användaren (eller tom sträng om det blir null)
            string input = Console.ReadLine() ?? string.Empty;

            // Försöker göra om texten till ett heltal
            if (!int.TryParse(input, out auctionId))
            {
                // Om konverteringen misslyckas informerar vi användaren
                Console.WriteLine("Ogiltigt värde. Skriv in ett heltal för AuctionId.");
                // Går vidare till nästa varv i loopen
                continue;
            }

            // Sätter en bool som markerar om vi hittat en matchande auktion
            bool found = false;

            // Går igenom alla auktioner
            foreach (Auction auction in allAuctions)
            {
                // Kontrollerar om auktionens Id matchar det som användaren skrev in
                if (auction.Id == auctionId)
                {
                    // Sparar referensen till den valda auktionen
                    selectedAuction = auction;
                    // Markerar att vi hittat en auktion
                    found = true;
                    // Avbryter loopen eftersom vi inte behöver leta mer
                    break;
                }
            }

            // Om vi hittade en auktion med det Id:t
            if (found && selectedAuction != null)
            {
                // Avbryter while-loopen eftersom vi nu har en giltig auktion
                break;
            }

            // Om vi inte hittade någon auktion med det angivna Id:t
            Console.WriteLine("Det finns ingen auktion med det Id:t. Försök igen.");
        }

        // Rensar skärmen för att visa resultatet tydligt
        Console.Clear();

        // Hämtar alla bud för den valda auktionen
        List<Bid> bids = _bidService.GetBidsByAuction(selectedAuction.Id);

        // Skriver ut rubrik för resultatet
        Console.WriteLine("=== BUDHISTORIK ===");

        // Visar inloggningsstatus under rubriken
        if (LoginCheck.CurrentUser != null)
        {
            // Visar vilket användarnamn som är inloggat
            Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        }
        else
        {
            // Visar att ingen är inloggad
            Console.WriteLine("Ej inloggad");
        }
        // Skriver ut en tom rad för att skapa mellanrum
        Console.WriteLine();

        // Skriver ut information om den valda auktionen
        Console.WriteLine($"Auktion ID: {selectedAuction.Id}");
        Console.WriteLine($"Auktion: {selectedAuction.Title}");
        Console.WriteLine($"Beskrivning: {selectedAuction.Description}");
        Console.WriteLine($"Minsta bud: {selectedAuction.MinimumBid} kr");
        Console.WriteLine($"Publicerad: {selectedAuction.StartDate:yyyy-MM-dd HH:mm}");
        Console.WriteLine($"Slutar: {selectedAuction.EndDate:yyyy-MM-dd HH:mm}");
        // Skriver ut en tom rad för att separera
        Console.WriteLine();

        // Om det inte finns några bud
        if (bids.Count == 0)
        {
            // Informerar att det inte finns några bud
            Console.WriteLine("Det finns inga bud på den här auktionen ännu.");
        }
        else
        {
            // Visar alla bud sorterade från högsta till lägsta
            // Sorterar listan så att högsta budet kommer först
            List<Bid> sortedBids = bids.OrderByDescending(b => b.Amount).ToList();

            // Loopar igenom alla bud och visar dem snyggt
            foreach (Bid bid in sortedBids)
            {
                // Hämtar användaren som la budet baserat på UserId
                User? bidder = _userService.GetById(bid.UserId);

                // Om användaren hittades, visa användarnamnet
                if (bidder != null)
                {
                    // Skriver ut användarnamnet på den som la budet
                    Console.WriteLine(bidder.Username);
                }
                else
                {
                    // Om användaren inte hittades, visa ett meddelande
                    Console.WriteLine("Okänd användare");
                }

                // Skriver ut budbeloppet
                Console.WriteLine($"Bud: {bid.Amount} kr");
                // Skriver ut när budet lades
                Console.WriteLine($"Tid: {bid.BidTime:yyyy-MM-dd HH:mm}");
                // Skriver ut en tom rad för att separera buden visuellt
                Console.WriteLine();
            }
        }

        // Skriver ut en tom rad för tydlighet
        Console.WriteLine();
        // Väntar på att användaren trycker Enter innan vi går tillbaka till menyn
        Console.WriteLine("Tryck Enter för att gå tillbaka...");
        Console.ReadLine();

    }
}
