using System;
using System.Collections.Generic;
using System.Linq;

// Handler som hanterar allt som har med att visa budhistorik att göra
public class ShowBidHistoryHandler
{
    // Service som håller reglerna för budgivning
    private readonly BidService _bidService;

    // Service som hämtar information om auktioner
    private readonly AuctionService _auctionService;

    // Service som hämtar information om användare
    private readonly UserService _userService;

    // Konstruktor som tar emot de services som behövs
    public ShowBidHistoryHandler(BidService bidService, AuctionService auctionService, UserService userService)
    {
        _bidService = bidService;
        _auctionService = auctionService;
        _userService = userService;
    }

    // Metod som visar budhistorik för en vald auktion
    public void Handle()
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
