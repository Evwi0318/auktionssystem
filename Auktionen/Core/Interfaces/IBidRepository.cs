
public interface IBidRepository
{
    // Lägger till ett nytt bud i databasen
    void Add(Bid bid);

    // Hämtar alla bud för en viss auktion genom id                        
    List<Bid> GetBidsByAuction(int auctionId);

    // Hämtar det högsta budet för en auktion
    Bid? GetHighestBid(int auctionId);

    // Kollar om en användare redan har lagt bud på en auktion        
    bool UserHasBid(int userId, int auctionId);
}

