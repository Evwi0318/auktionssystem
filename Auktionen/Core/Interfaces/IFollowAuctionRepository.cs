
public interface IFollowAuctionRepository
{
    // Låter en användare följa en auktion
    void Follow(int userId, int auctionId);

    // Hämtar alla auktioner som en användare följer   
    List<FollowAuction> GetFollowedAuctions(int userId);
}

