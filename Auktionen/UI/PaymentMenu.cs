using System;
using System.Collections.Generic;
using System.Linq;

// Meny för allt som har med betalningar att göra
public class PaymentMenu
{
    // Service som hanterar betalningar
    private readonly PaymentService _paymentService;
    
    // Service för att hantera auktioner
    private readonly AuctionService _auctionService;
    
    // Service för att hantera bud
    private readonly BidService _bidService;

    // Konstruktorn – körs när PaymentMenu skapas
    public PaymentMenu()
    {
        // Skapar en ny databaskoppling
        DbConnection dbConnection = new DbConnection();

        // Skapar ett PaymentRepository för att kunna hantera betalningar
        PaymentRepository paymentRepository = new PaymentRepository(dbConnection);

        // Skapar ett AuctionRepository för att kunna hämta auktioner
        AuctionRepository auctionRepository = new AuctionRepository(dbConnection);

        // Skapar AuctionService och skickar in AuctionRepository
        _auctionService = new AuctionService(auctionRepository);

        // Skapar ett BidRepository för att kunna hämta bud
        BidRepository bidRepository = new BidRepository(dbConnection);

        // Skapar BidService och skickar in BidRepository
        _bidService = new BidService(bidRepository);

        // Skapar PaymentService och skickar in PaymentRepository, AuctionService och BidService
        _paymentService = new PaymentService(paymentRepository, _auctionService, _bidService);
    }

    // Visar menyn i en loop
    public void Show()
    {
        while (true) // Fortsätter visa menyn tills användaren väljer 0
        {
            Console.Clear(); // Rensar skärmen
            Console.WriteLine("=== BETALNINGS-MENY ===");
            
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
            
            Console.WriteLine("1. Bekräfta betalning för vinnande bud");
            Console.WriteLine("2. Visa betalnings Historik");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            // Läser input, om användaren bara trycker Enter får vi en tom sträng
            string choice = Console.ReadLine() ?? string.Empty; // Läser input

            if (choice == "1")
            {
                // Anropar metoden som hanterar bekräfta betalning
                ConfirmPayment();
            }
            else if (choice == "2")
            {
                // Anropar metoden som visar betalningshistorik
                ShowPaymentHistory();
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

    // Metod som hanterar bekräfta betalning
    private void ConfirmPayment()
    {
        // Rensar skärmen så vi får en tydlig vy
        Console.Clear();

        // Kontrollerar att någon användare är inloggad
        if (LoginCheck.CurrentUser == null)
        {
            // Meddelar användaren att inloggning krävs
            Console.WriteLine("Du måste vara inloggad för att bekräfta betalning.");
            // Väntar på Enter innan vi går tillbaka
            Console.ReadLine();
            // Avslutar metoden om ingen är inloggad
            return;
        }

        // Skriver ut rubrik för vyn
        Console.WriteLine("=== Bekräfta Betalning ===");

        // Visar inloggningsstatus under rubriken
        Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        // Skriver ut en tom rad för att skapa mellanrum
        Console.WriteLine();

        // Hämtar alla vunna auktioner som inte är betalda ännu
        List<Auction> wonAuctions = _paymentService.GetWonAuctions(LoginCheck.CurrentUser.Id);

        // Om det inte finns några vunna auktioner
        if (wonAuctions.Count == 0)
        {
            // Informerar att det inte finns några vunna auktioner att betala
            Console.WriteLine("Du har inga vunna auktioner att bekräfta betalning för.");
            // Väntar på Enter innan vi går tillbaka
            Console.ReadLine();
            // Avslutar metoden om inga vunna auktioner hittas
            return;
        }

        // Loopar igenom alla vunna auktioner och visar dem
        foreach (Auction auction in wonAuctions)
        {
            // Hämtar det högsta budet för auktionen
            Bid? highestBid = _bidService.GetHighestBid(auction.Id);

            // Skriver ut Id för auktionen
            Console.WriteLine($"Id: {auction.Id}");
            // Skriver ut titeln på auktionen
            Console.WriteLine($"{auction.Title}");
            // Skriver ut beskrivningen
            Console.WriteLine($"Description: {auction.Description}");
            // Skriver ut minsta bud
            Console.WriteLine($"minimumBid: {auction.MinimumBid}kr");
            // Skriver ut när auktionen skapades
            Console.WriteLine($"Skapad: {auction.StartDate:yyyy-MM-dd HH:mm}");
            // Skriver ut när auktionen slutade
            Console.WriteLine($"Slutade: {auction.EndDate:yyyy-MM-dd HH:mm}");
            
            // Om det finns ett högsta bud, visa det
            if (highestBid != null)
            {
                // Skriver ut vinnande budet
                Console.WriteLine($"Du vann med ett  Bud på: {highestBid.Amount}kr");
            }
            
            // Skriver ut en tom rad för att separera auktionerna visuellt
            Console.WriteLine();
        }

        // Variabel som kommer hålla Id för auktionen användaren vill bekräfta betalning för
        int auctionId;

        // Loop som körs tills användaren har skrivit in ett giltigt AuctionId
        while (true)
        {
            // Ber användaren skriva in Id för auktionen som de vill bekräfta betalning för
            Console.Write("ANGE AuktionID  FÖR ATT BEKRÄFTA BETALNING: ");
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

            // Kontrollerar om auktionen finns i listan med vunna auktioner
            bool found = wonAuctions.Any(a => a.Id == auctionId);

            // Om auktionen hittades
            if (found)
            {
                // Avbryter while-loopen eftersom vi nu har en giltig auktion
                break;
            }

            // Om auktionen inte hittades
            Console.WriteLine("Det finns ingen vunnen auktion med det Id:t. Försök igen.");
        }

        // Bekräftar betalningen för den valda auktionen
        _paymentService.ConfirmPayment(LoginCheck.CurrentUser.Id, auctionId);

        // Rensar skärmen för att visa bekräftelsen
        Console.Clear();

        // Skriver ut bekräftelsemeddelandet
        Console.WriteLine("TACK, BETALNINGEN ÄR  BEKRÄFTAD !");
        // Väntar på Enter innan vi går tillbaka
        Console.ReadLine();
    }

    // Metod som visar betalningshistorik
    private void ShowPaymentHistory()
    {
        // Rensar skärmen så vi får en tydlig vy
        Console.Clear();

        // Kontrollerar att någon användare är inloggad
        if (LoginCheck.CurrentUser == null)
        {
            // Meddelar användaren att inloggning krävs
            Console.WriteLine("Du måste vara inloggad för att se betalningshistorik.");
            // Väntar på Enter innan vi går tillbaka
            Console.ReadLine();
            // Avslutar metoden om ingen är inloggad
            return;
        }

        // Skriver ut rubrik för vyn
        Console.WriteLine("=== BETALNINGS HISTORIK ===");

        // Visar inloggningsstatus under rubriken
        Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        // Skriver ut en tom rad för att skapa mellanrum
        Console.WriteLine();

        // Hämtar alla bekräftade betalningar för den inloggade användaren
        List<Payment> payments = _paymentService.GetPaymentHistory(LoginCheck.CurrentUser.Id);

        // Om det inte finns några betalningar
        if (payments.Count == 0)
        {
            // Informerar att det inte finns någon betalningshistorik
            Console.WriteLine("Du har ingen betalningshistorik.");
        }
        else
        {
            // Loopar igenom alla betalningar och visar dem
            foreach (Payment payment in payments)
            {
                // Hämtar auktionen för betalningen
                Auction? auction = _auctionService.GetAuctionById(payment.AuctionId);

                // Om auktionen hittades
                if (auction != null)
                {
                    // Skriver ut Id för auktionen
                    Console.WriteLine($"Id: {auction.Id}");
                    // Skriver ut titeln på auktionen
                    Console.WriteLine($"{auction.Title}");
                    // Skriver ut beskrivningen
                    Console.WriteLine($"Description: {auction.Description}");
                    // Skriver ut minsta bud
                    Console.WriteLine($"minimumBid: {auction.MinimumBid}kr");
                    // Skriver ut när auktionen skapades
                    Console.WriteLine($"Skapad: {auction.StartDate:yyyy-MM-dd HH:mm}");
                    // Skriver ut när auktionen slutade
                    Console.WriteLine($"Slutade: {auction.EndDate:yyyy-MM-dd HH:mm}");
                    // Skriver ut vinnande budet
                    Console.WriteLine($"Du vann med ett  Bud på: {payment.Amount}kr");
                    // Skriver ut när betalningen bekräftades
                    Console.WriteLine($"Auktion Betald; {payment.PaidAt:yyyy-MM-dd HH:mm}");
                    // Skriver ut en tom rad för att separera betalningarna visuellt
                    Console.WriteLine();
                }
            }
        }

        // Skriver ut en tom rad för tydlighet
        Console.WriteLine();
        // Väntar på att användaren trycker Enter innan vi går tillbaka till menyn
        Console.WriteLine("Tryck Enter för att gå tillbaka...");
        Console.ReadLine();
    }
}
