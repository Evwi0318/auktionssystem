using System;
using System.Collections.Generic;   // Behövs för List<Bid>
using System.Linq;                  // Behövs för LINQ-operationer

// Service som innehåller regler för budgivning
public class BidService
{
    // Repository som pratar med Bid-tabellen i databasen
    private readonly IBidRepository _bidRepository;
    
    // Service för att hantera notiser
    private readonly NotificationService? _notificationService;
    
    // Service för att hämta auktioner
    private readonly AuctionService? _auctionService;

    // Konstruktorn tar emot ett IBidRepository och valfritt NotificationService och AuctionService
    public BidService(IBidRepository bidRepository, NotificationService? notificationService = null, AuctionService? auctionService = null)
    {
        // Sparar repositoryt i den privata variabeln så resten av klassen kan använda det
        _bidRepository = bidRepository;
        // Sparar NotificationService om det finns
        _notificationService = notificationService;
        // Sparar AuctionService om det finns
        _auctionService = auctionService;
    }

    // Metod som skapar och sparar ett nytt bud
    public void PlaceBid(int userId, int auctionId, int amount)
    {
        // Hämtar det tidigare högsta budet för auktionen (innan det nya budet läggs)
        Bid? previousHighestBid = _bidRepository.GetHighestBid(auctionId);
        
        // Hämtar alla bud för auktionen INNAN det nya budet läggs
        List<Bid> allBidsBeforeNewBid = _bidRepository.GetBidsByAuction(auctionId);
        
        // Skapar ett nytt Bid-objekt som representerar budet användaren lägger
        Bid bid = new Bid
        {
            UserId = userId,           // Sätter vilken användare som lägger budet
            AuctionId = auctionId,     // Sätter vilken auktion budet gäller
            Amount = amount,           // Sätter hur mycket användaren bjuder
            BidTime = DateTime.Now     // Sätter tiden då budet lades till nuvarande tid
        };

        // Skickar budet till repositoryt som sparar det i databasen
        _bidRepository.Add(bid);
        
        // Om det fanns ett tidigare högsta bud och det nya budet är högre
        if (previousHighestBid != null && amount > previousHighestBid.Amount)
        {
            // Om NotificationService och AuctionService finns, skapa notiser
            if (_notificationService != null && _auctionService != null)
            {
                // Hämtar auktionen för att få titeln
                Auction? auction = _auctionService.GetAuctionById(auctionId);
                
                // Om auktionen hittades och auktionen är aktiv (inte stängd)
                if (auction != null && !auction.IsClosed)
                {
                    // Hittar det tidigare högsta beloppet (innan det nya budet)
                    int previousHighestAmount = previousHighestBid.Amount;
                    
                    // Hittar alla unika användare som hade det tidigare högsta budet (förutom den som just la budet)
                    var outbidUserIds = allBidsBeforeNewBid
                        .Where(b => b.Amount == previousHighestAmount && b.UserId != userId)
                        .Select(b => b.UserId)
                        .Distinct()
                        .ToList();
                    
                    // Skapar notiser för alla användare som blev överbudade (endast om auktionen är aktiv)
                    foreach (int outbidUserId in outbidUserIds)
                    {
                        // Skapar en notis för varje användare som blev överbudad
                        _notificationService.CreateOutbidNotification(outbidUserId, auctionId, auction.Title);
                    }
                }
            }
        }
    }

    // Metod som hämtar det högsta budet för en viss auktion
    public Bid? GetHighestBid(int auctionId)
    {
        // Anropar repositoryt som letar upp det högsta budet i databasen
        Bid? highestBid = _bidRepository.GetHighestBid(auctionId);

        // Returnerar det högsta budet (eller null om det inte finns några bud)
        return highestBid;
    }

    // Metod som hämtar alla bud för en viss auktion
    public List<Bid> GetBidsByAuction(int auctionId)
    {
        // Anropar repositoryt som hämtar alla bud kopplade till auktionen
        List<Bid> bids = _bidRepository.GetBidsByAuction(auctionId);

        // Returnerar listan med alla bud (kan vara tom om inga bud finns)
        return bids;
    }

    // Metod som kollar om en viss användare redan har lagt bud på en viss auktion
    public bool UserHasBid(int userId, int auctionId)
    {
        // Anropar repositoryt som kollar i databasen om det finns ett bud
        bool hasBid = _bidRepository.UserHasBid(userId, auctionId);

        // Returnerar true om användaren har lagt minst ett bud, annars false
        return hasBid;
    }
}

