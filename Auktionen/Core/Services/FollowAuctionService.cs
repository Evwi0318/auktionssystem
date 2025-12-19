using System;
using System.Collections.Generic;

public class FollowAuctionService
{
    private readonly IFollowAuctionRepository _followAuctionRepository;

    public FollowAuctionService(IFollowAuctionRepository followAuctionRepository)
    {
        _followAuctionRepository = followAuctionRepository;
    }

    public void FollowAuction(int userId, int auctionId)
    {
        if (userId <= 0)
            throw new ArgumentException("Ogiltig användare.");

        if (auctionId <= 0)
            throw new ArgumentException("Ogiltigt auktion-ID.");

        _followAuctionRepository.Follow(userId, auctionId);
    }

    public List<FollowAuction> GetFollowedAuctionsForUser(int userId)
    {
        if (userId <= 0)
            throw new ArgumentException("Ogiltig användare.");

        return _followAuctionRepository.GetFollowedAuctions(userId);
    }
}
