using System;
using System.Collections.Generic;

public class BidService
{
    private readonly IBidRepository _bidRepository;
    private readonly NotificationService? _notificationService;
    private readonly AuctionService? _auctionService;

    public BidService(
        IBidRepository bidRepository,
        NotificationService? notificationService = null,
        AuctionService? auctionService = null)
    {
        _bidRepository = bidRepository;
        _notificationService = notificationService;
        _auctionService = auctionService;
    }

    public void PlaceBid(int userId, int auctionId, int amount)
    {
        if (userId <= 0)
            throw new ArgumentException("Ogiltig användare.");

        if (auctionId <= 0)
            throw new ArgumentException("Ogiltigt AuctionId.");

        if (amount <= 0)
            throw new ArgumentException("Bud måste vara större än 0.");

        if (_auctionService == null)
            throw new InvalidOperationException("AuctionService saknas.");

        Auction? auction = _auctionService.GetAuctionById(auctionId);

        if (auction == null)
            throw new InvalidOperationException("Auktionen finns inte.");

        if (auction.IsClosed)
            throw new InvalidOperationException("Auktionen är stängd.");

        if (amount < auction.MinimumBid)
            throw new InvalidOperationException("Budet är lägre än minimibudet.");

        Bid? highestBid = _bidRepository.GetHighestBid(auctionId);

        if (highestBid != null)
        {
            if (amount <= highestBid.Amount)
                throw new InvalidOperationException("Budet måste vara högre än nuvarande högsta bud.");

            if (highestBid.UserId == userId)
                throw new InvalidOperationException("Du leder redan auktionen.");
        }

        List<Bid> previousBids = _bidRepository.GetBidsByAuction(auctionId);

        Bid bid = new Bid
        {
            UserId = userId,
            AuctionId = auctionId,
            Amount = amount,
            BidTime = DateTime.Now
        };

        _bidRepository.Add(bid);

        if (_notificationService == null || highestBid == null)
            return;

        int previousAmount = highestBid.Amount;
        List<int> notifiedUsers = new List<int>();

        foreach (Bid oldBid in previousBids)
        {
            if (oldBid.Amount == previousAmount && oldBid.UserId != userId)
            {
                bool alreadyAdded = false;

                foreach (int id in notifiedUsers)
                {
                    if (id == oldBid.UserId)
                    {
                        alreadyAdded = true;
                        break;
                    }
                }

                if (!alreadyAdded)
                {
                    notifiedUsers.Add(oldBid.UserId);
                }
            }
        }

        foreach (int outbidUserId in notifiedUsers)
        {
            _notificationService.CreateOutbidNotification(
                outbidUserId,
                auctionId,
                auction.Title
            );
        }
    }

    public Bid? GetHighestBid(int auctionId)
    {
        return _bidRepository.GetHighestBid(auctionId);
    }

    public List<Bid> GetBidsByAuction(int auctionId)
    {
        return _bidRepository.GetBidsByAuction(auctionId);
    }

    public bool UserHasBid(int userId, int auctionId)
    {
        return _bidRepository.UserHasBid(userId, auctionId);
    }
}
