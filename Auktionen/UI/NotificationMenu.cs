using System;
using System.Collections.Generic;
using System.Linq;

// Meny för att visa notiser
public class NotificationMenu
{
    // Service som hanterar notiser
    private readonly NotificationService _notificationService;
    
    // Service för att hantera auktioner
    private readonly AuctionService _auctionService;
    
    // Service för att hantera bud
    private readonly BidService _bidService;

    // Konstruktorn – körs när NotificationMenu skapas
    public NotificationMenu()
    {
        // Skapar en ny databaskoppling
        DbConnection dbConnection = new DbConnection();

        // Skapar ett UserRepository för att kunna hämta användare
        UserRepository userRepository = new UserRepository(dbConnection);

        // Skapar UserService och skickar in UserRepository
        UserService userService = new UserService(userRepository);

        // Skapar ett NotificationRepository för att kunna hantera notiser
        NotificationRepository notificationRepository = new NotificationRepository(dbConnection);

        // Skapar NotificationService och skickar in NotificationRepository och UserService
        _notificationService = new NotificationService(notificationRepository, userService);
        
        // Skapar ett AuctionRepository för att kunna hämta auktioner
        AuctionRepository auctionRepository = new AuctionRepository(dbConnection);
        
        // Skapar AuctionService och skickar in AuctionRepository
        _auctionService = new AuctionService(auctionRepository);
        
        // Skapar ett BidRepository för att kunna hämta bud
        BidRepository bidRepository = new BidRepository(dbConnection);
        
        // Skapar BidService och skickar in BidRepository
        _bidService = new BidService(bidRepository);
    }

    // Visar menyn med alla notiser
    public void Show()
    {
        // Rensar skärmen så vi får en tydlig vy
        Console.Clear();

        // Kontrollerar om någon är inloggad
        if (LoginCheck.CurrentUser == null)
        {
            // Informerar att användaren måste vara inloggad
            Console.WriteLine("Du måste vara inloggad för att se notiser.");
            // Väntar på Enter innan vi går tillbaka
            Console.ReadLine();
            // Avslutar metoden om ingen är inloggad
            return;
        }

        // Skriver ut rubrik för vyn
        Console.WriteLine("=== NOTISER ===");

        // Visar inloggningsstatus under rubriken
        Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        // Skriver ut en tom rad för att skapa mellanrum
        Console.WriteLine();

        // Kontrollerar om auktioner har stängts och skapar vinnar-notiser
        CheckAndCloseAuctions();

        // Rensar notiser för stängda auktioner
        CleanupNotificationsForClosedAuctions();

        // Hämtar alla notiser för den inloggade användaren (sorterade med nyaste först)
        List<Notification> notifications = _notificationService.GetNotificationsByUserId(LoginCheck.CurrentUser.Id);

        // Om det inte finns några notiser
        if (notifications.Count == 0)
        {
            // Informerar att det inte finns några notiser
            Console.WriteLine("Du har inga notiser.");
        }
        else
        {
            // Loopar igenom alla notiser och visar dem
            foreach (Notification notification in notifications)
            {
                // Skriver ut meddelandet från notisen
                Console.WriteLine(notification.Message);
                // Skriver ut en tom rad för att separera notiserna visuellt
                Console.WriteLine();
            }
        }

        // Skriver ut en tom rad för tydlighet
        Console.WriteLine();
        // Väntar på att användaren trycker Enter innan vi går tillbaka till menyn
        Console.WriteLine("Tryck Enter för att gå tillbaka...");
        Console.ReadLine();
    }

    // Metod som kontrollerar om auktioner har stängts och skapar vinnar-notiser
    private void CheckAndCloseAuctions()
    {
        // Hämtar alla auktioner som ska stängas (EndDate har passerat men IsClosed är fortfarande false)
        List<Auction> auctionsToClose = _auctionService.GetAuctionsToClose();

        // Loopar igenom alla auktioner som ska stängas
        foreach (Auction auction in auctionsToClose)
        {
            // Hämtar det högsta budet för auktionen
            Bid? highestBid = _bidService.GetHighestBid(auction.Id);

            // Om det finns ett högsta bud (någon har vunnit)
            if (highestBid != null)
            {
                // Skapar en vinnar-notis för användaren som vann
                _notificationService.CreateWinNotification(
                    highestBid.UserId, 
                    auction.Id, 
                    auction.Title, 
                    highestBid.Amount
                );
            }

            // Stänger auktionen genom att sätta IsClosed till true
            auction.IsClosed = true;
            
            // Uppdaterar auktionen i databasen
            _auctionService.UpdateAuction(auction);
        }
    }

    // Metod som rensar notiser för stängda auktioner
    private void CleanupNotificationsForClosedAuctions()
    {
        // Hämtar alla auktioner
        List<Auction> allAuctions = _auctionService.GetAllAuctions();
        
        // Filtrerar ut stängda auktioner
        List<int> closedAuctionIds = allAuctions
            .Where(a => a.IsClosed)
            .Select(a => a.Id)
            .ToList();
        
        // Om det finns stängda auktioner, rensa notiser för dem
        if (closedAuctionIds.Count > 0)
        {
            // Rensar notiser för alla stängda auktioner
            _notificationService.RemoveNotificationsForClosedAuctions(closedAuctionIds);
        }
    }
}

