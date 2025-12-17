using System.Collections.Generic;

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


    // Hämtar alla poster där en användare följer auktioner
    // (Används av menyn för att kunna visa vilka auktioner en användare följer)
    public List<FollowAuction> GetFollowedAuctionsForUser(int userId)
    {
        return _followAuctionRepository.GetFollowedAuctions(userId);
    }


}
