
public interface IFollowAuctionRepository
{
    void Follow(int userId, int auctionId);

    List<FollowAuction> GetFollowedAuctions(int userId);
}

