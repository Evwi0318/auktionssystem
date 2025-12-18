using System;
using System.Collections.Generic;

public class NotificationMenu
{
    private readonly NotificationService _notificationService;
    private readonly AuctionService _auctionService;
    private readonly BidService _bidService;

    public NotificationMenu()
    {
        DbConnection dbConnection = new DbConnection();

        UserRepository userRepository = new UserRepository(dbConnection);
        UserService userService = new UserService(userRepository);

        NotificationRepository notificationRepository =
            new NotificationRepository(dbConnection);

        _notificationService =
            new NotificationService(notificationRepository, userService);

        AuctionRepository auctionRepository =
            new AuctionRepository(dbConnection);

        _auctionService = new AuctionService(auctionRepository);

        BidRepository bidRepository = new BidRepository(dbConnection);

        _bidService = new BidService(bidRepository, _notificationService, _auctionService);
    }

    public void Show()
    {
        Console.Clear();
        Console.WriteLine("=== NOTISER ===");

        if (LoginCheck.CurrentUser != null)
            Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        else
            Console.WriteLine("Ej inloggad");

        Console.WriteLine();

        try
        {
            CheckAndCloseAuctions();
            CleanupNotificationsForClosedAuctions();

            List<Notification> notifications =
                _notificationService.GetNotificationsByUserId(
                    LoginCheck.CurrentUser.Id);

            foreach (Notification notification in notifications)
            {
                Console.WriteLine(notification.Message);
                Console.WriteLine();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine("Tryck Enter för att gå tillbaka...");
        Console.ReadLine();
    }

    private void CheckAndCloseAuctions()
    {
        List<Auction> auctionsToClose =
            _auctionService.GetAuctionsToClose();

        foreach (Auction auction in auctionsToClose)
        {
            Bid? highestBid =
                _bidService.GetHighestBid(auction.Id);

            if (highestBid != null)
            {
                _notificationService.CreateWinNotification(
                    highestBid.UserId,
                    auction.Id,
                    auction.Title,
                    highestBid.Amount
                );
            }

            auction.IsClosed = true;
            _auctionService.UpdateAuction(auction);
        }
    }

    private void CleanupNotificationsForClosedAuctions()
    {
        List<Auction> allAuctions =
            _auctionService.GetAllAuctions();

        List<int> closedAuctionIds =
            new List<int>();

        foreach (Auction auction in allAuctions)
        {
            if (auction.IsClosed)
            {
                closedAuctionIds.Add(auction.Id);
            }
        }

        _notificationService.RemoveNotificationsForClosedAuctions(
            closedAuctionIds
        );
    }
}
