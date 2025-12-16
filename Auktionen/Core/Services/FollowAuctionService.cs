

// Service för att följa auktioner
public class FollowAuctionService
{
    private readonly IFollowAuctionRepository _followAuctionRepository;

    public FollowAuctionService(IFollowAuctionRepository followAuctionRepository)
    {
        _followAuctionRepository = followAuctionRepository;
    }


    // Följer en auktion (sparar UserId + AuctionId)
    public void FollowAuction(int userId, int auctionId)
    {
        _followAuctionRepository.Follow(userId, auctionId);
    }





}
