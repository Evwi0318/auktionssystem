using System;
using System.Collections.Generic;

public class NotificationService
{
    private readonly INotificationRepository _notificationRepository;
    private readonly UserService _userService;

    public NotificationService(
        INotificationRepository notificationRepository,
        UserService userService)
    {
        _notificationRepository = notificationRepository;
        _userService = userService;
    }

    public void CreateOutbidNotification(int userId, int auctionId, string auctionTitle)
    {
        if (userId <= 0)
            throw new ArgumentException("Ogiltig användare.");

        if (auctionId <= 0)
            throw new ArgumentException("Ogiltig auktion.");

        if (string.IsNullOrWhiteSpace(auctionTitle))
            throw new ArgumentException("Ogiltig auktionstitel.");

        User user = _userService.GetById(userId);

        Notification notification = new Notification
        {
            UserId = userId,
            AuctionId = auctionId,
            Message =
                "Hej " + user.Username +
                ", du har blivit överbjuden på auktionen " +
                auctionTitle +
                " (ID: " + auctionId + ").",
            CreatedAt = DateTime.Now
        };

        _notificationRepository.Add(notification);
    }

    public void CreateWinNotification(
        int userId,
        int auctionId,
        string auctionTitle,
        int winningAmount)
    {
        if (userId <= 0)
            throw new ArgumentException("Ogiltig användare.");

        if (auctionId <= 0)
            throw new ArgumentException("Ogiltig auktion.");

        if (string.IsNullOrWhiteSpace(auctionTitle))
            throw new ArgumentException("Ogiltig auktionstitel.");

        if (winningAmount <= 0)
            throw new ArgumentException("Ogiltigt belopp.");

        User user = _userService.GetById(userId);

        Notification notification = new Notification
        {
            UserId = userId,
            AuctionId = auctionId,
            Message =
                "Grattis " + user.Username +
                "! Du vann auktionen " +
                auctionTitle +
                " (ID: " + auctionId +
                ") med budet " +
                winningAmount + " kr.",
            CreatedAt = DateTime.Now
        };

        _notificationRepository.Add(notification);
    }

    public List<Notification> GetNotificationsByUserId(int userId)
    {
        if (userId <= 0)
            throw new ArgumentException("Ogiltig användare.");

        return _notificationRepository.GetByUserId(userId);
    }

    public void RemoveNotificationByUserAndAuction(int userId, int auctionId)
    {
        if (userId <= 0)
            throw new ArgumentException("Ogiltig användare.");

        if (auctionId <= 0)
            throw new ArgumentException("Ogiltig auktion.");

        _notificationRepository.RemoveByUserAndAuction(userId, auctionId);
    }

    public int GetNotificationCount(int userId)
    {
        if (userId <= 0)
            throw new ArgumentException("Ogiltig användare.");

        return _notificationRepository.CountByUserId(userId);
    }

    public void RemoveNotificationsForClosedAuctions(List<int> closedAuctionIds)
    {
        if (closedAuctionIds == null)
            throw new ArgumentException("Ogiltig lista.");

        _notificationRepository.RemoveNotificationsForClosedAuctions(
            closedAuctionIds
        );
    }
}
