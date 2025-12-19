
public interface IBidRepository
{
    void Add(Bid bid);

    List<Bid> GetBidsByAuction(int auctionId);

    Bid? GetHighestBid(int auctionId);

    bool UserHasBid(int userId, int auctionId);
}

