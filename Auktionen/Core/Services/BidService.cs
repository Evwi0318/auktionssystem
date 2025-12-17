using System;
using System.Collections.Generic;   // Behövs för List<Bid>

// Service som innehåller regler för budgivning
public class BidService
{
    // Repository som pratar med Bid-tabellen i databasen
    private readonly IBidRepository _bidRepository;

    // Konstruktorn tar emot ett IBidRepository så vi kan använda det i metoderna
    public BidService(IBidRepository bidRepository)
    {
        // Sparar repositoryt i den privata variabeln så resten av klassen kan använda det
        _bidRepository = bidRepository;
    }

    // Metod som skapar och sparar ett nytt bud
    public void PlaceBid(int userId, int auctionId, int amount)
    {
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

