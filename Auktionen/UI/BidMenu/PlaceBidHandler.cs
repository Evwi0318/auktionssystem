using System;
using System.Collections.Generic;

public class PlaceBidHandler
{
    private readonly BidService _bidService;
    private readonly AuctionService _auctionService;
    private readonly NotificationService? _notificationService;

    public PlaceBidHandler(
        BidService bidService,
        AuctionService auctionService,
        NotificationService? notificationService)
    {
        _bidService = bidService;
        _auctionService = auctionService;
        _notificationService = notificationService;
    }

    public void Handle()
    {
        Console.Clear();

        if (LoginCheck.CurrentUser == null)
        {
            Console.WriteLine("Du måste vara inloggad för att lägga bud.");
            Console.ReadLine();
            return;
        }

        List<Auction> activeAuctions = _auctionService.GetActiveAuctions();

        if (activeAuctions.Count == 0)
        {
            Console.WriteLine("Det finns inga aktiva auktioner.");
            Console.ReadLine();
            return;
        }

        Console.WriteLine("=== AKTIVA AUKTIONER ===");
        Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        Console.WriteLine();

        foreach (Auction auction in activeAuctions)
        {
            int daysLeft = (auction.EndDate - DateTime.Now).Days;
            if (daysLeft < 0) daysLeft = 0;

            Console.WriteLine($"ID: {auction.Id} | {auction.Title}");
            Console.WriteLine($"Minsta bud: {auction.MinimumBid} kr");
            Console.WriteLine($"Slutar: {auction.EndDate:yyyy-MM-dd HH:mm} (Dagar kvar: {daysLeft})");
            Console.WriteLine();
        }

        Console.Write("AuctionId: ");
        int auctionId = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Budbelopp: ");
        int amount = int.Parse(Console.ReadLine() ?? "0");

        try
        {
            _bidService.PlaceBid(
                LoginCheck.CurrentUser.Id,
                auctionId,
                amount
            );

            if (_notificationService != null)
            {
                _notificationService.RemoveNotificationByUserAndAuction(
                    LoginCheck.CurrentUser.Id,
                    auctionId
                );
            }

            Console.WriteLine("Budet är lagt!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.ReadLine();
    }
}
