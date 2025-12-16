

// Service för att följa auktioner
public class FollowAuctionService
{
    private readonly IFollowAuctionRepository _followAuctionRepository;

    public FollowAuctionService(IFollowAuctionRepository followAuctionRepository)
    {
        _followAuctionRepository = followAuctionRepository;
    }


}
