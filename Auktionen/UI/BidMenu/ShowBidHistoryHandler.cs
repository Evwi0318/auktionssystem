using System;
using System.Collections.Generic;

public class ShowBidHistoryHandler
{
    private readonly BidService _bidService;
    private readonly AuctionService _auctionService;
    private readonly UserService _userService;

    public ShowBidHistoryHandler(
        BidService bidService,
        AuctionService auctionService,
        UserService userService)
    {
        _bidService = bidService;
        _auctionService = auctionService;
        _userService = userService;
    }

    public void Handle()
    {
        Console.Clear();

        List<Auction> auctions = _auctionService.GetAllAuctions();

        if (auctions.Count == 0)
        {
            Console.WriteLine("Det finns inga auktioner.");
            Console.ReadLine();
            return;
        }

        Console.WriteLine("=== BUDHISTORIK ===");

        if (LoginCheck.CurrentUser != null)
            Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        else
            Console.WriteLine("Ej inloggad");

        Console.WriteLine();

        foreach (Auction auction in auctions)
        {
            int daysLeft = (int)Math.Ceiling((auction.EndDate - DateTime.Now).TotalDays);
            if (daysLeft < 0) daysLeft = 0;

            Console.WriteLine($"ID: {auction.Id} | {auction.Title}");
            Console.WriteLine($"Beskrivning | {auction.Description}");
            Console.WriteLine($"MinstaBud  | {auction.MinimumBid} kr");
            Console.WriteLine($"Publicerad | {auction.StartDate:yyyy-MM-dd HH:mm}");
            Console.WriteLine($"Slutar     | {auction.EndDate:yyyy-MM-dd HH:mm} (Dagar kvar: {daysLeft})");
            Console.WriteLine();
        }

        Console.Write("Ange AuctionId: ");
        string input = Console.ReadLine() ?? string.Empty;

        if (!int.TryParse(input, out int auctionId))
            return;

        Auction selectedAuction = null;

        foreach (Auction auction in auctions)
        {
            if (auction.Id == auctionId)
            {
                selectedAuction = auction;
                break;
            }
        }

        if (selectedAuction == null)
            return;

        Console.Clear();

        List<Bid> bids = _bidService.GetBidsByAuction(selectedAuction.Id);

        Console.WriteLine("=== BUDHISTORIK ===");

        if (LoginCheck.CurrentUser != null)
            Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        else
            Console.WriteLine("Ej inloggad");

        Console.WriteLine();

        Console.WriteLine($"Auktion: {selectedAuction.Title}");
        Console.WriteLine();

        if (bids.Count == 0)
        {
            Console.WriteLine("Inga bud ännu.");
            Console.ReadLine();
            return;
        }

        for (int i = 0; i < bids.Count - 1; i++)
        {
            for (int j = i + 1; j < bids.Count; j++)
            {
                if (bids[j].Amount > bids[i].Amount)
                {
                    Bid temp = bids[i];
                    bids[i] = bids[j];
                    bids[j] = temp;
                }
            }
        }

        foreach (Bid bid in bids)
        {
            User user = _userService.GetById(bid.UserId);

            if (user != null)
                Console.WriteLine(user.Username);
            else
                Console.WriteLine("Okänd användare");

            Console.WriteLine($"Bud: {bid.Amount} kr");
            Console.WriteLine($"Tid: {bid.BidTime:yyyy-MM-dd HH:mm}");
            Console.WriteLine();
        }

        Console.WriteLine("Tryck Enter för att gå tillbaka...");
        Console.ReadLine();
    }
}
