using System;
using System.Collections.Generic;

// Handler som hanterar allt som har med att lägga bud att göra
public class PlaceBidHandler
{
    // Service som håller reglerna för budgivning
    private readonly BidService _bidService;

    // Service som hämtar information om auktioner
    private readonly AuctionService _auctionService;

    // Service som hanterar notiser
    private readonly NotificationService? _notificationService;

    // Konstruktor som tar emot de services som behövs
    public PlaceBidHandler(BidService bidService, AuctionService auctionService, NotificationService? notificationService)
    {
        _bidService = bidService;
        _auctionService = auctionService;
        _notificationService = notificationService;
    }

    // Metod som låter användaren starta budgivning på en auktion
    public void Handle()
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
}
