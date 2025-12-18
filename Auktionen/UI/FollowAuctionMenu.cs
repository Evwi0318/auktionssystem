using System;
using System.Collections.Generic;

public class FollowAuctionMenu
{
    private readonly FollowAuctionService _followAuctionService;
    private readonly AuctionService _auctionService;

    public FollowAuctionMenu(
        FollowAuctionService followAuctionService,
        AuctionService auctionService)
    {
        _followAuctionService = followAuctionService;
        _auctionService = auctionService;
    }

    public void Show()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== FÖLJ AUKTIONER ===");

            if (LoginCheck.CurrentUser != null)
                Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
            else
                Console.WriteLine("Ej inloggad");

            Console.WriteLine();
            Console.WriteLine("1. Följ en auktion");
            Console.WriteLine("2. Visa mina följda auktioner");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            string choice = Console.ReadLine() ?? string.Empty;

            if (choice == "1")
                FollowAuction();
            else if (choice == "2")
                ShowFollowedAuctions();
            else if (choice == "0")
                return;
        }
    }

    private void FollowAuction()
    {
        Console.Clear();
        Console.WriteLine("=== AKTIVA AUKTIONER ===");

        if (LoginCheck.CurrentUser != null)
            Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        else
            Console.WriteLine("Ej inloggad");

        Console.WriteLine();

        try
        {
            List<Auction> auctions = _auctionService.GetActiveAuctions();

            foreach (Auction auction in auctions)
            {
                int daysLeft = (auction.EndDate - DateTime.Now).Days;
                if (daysLeft < 0) daysLeft = 0;

                Console.WriteLine($"ID: {auction.Id} | {auction.Title}");
                Console.WriteLine($"Beskrivning | {auction.Description}");
                Console.WriteLine($"MinstaBud  | {auction.MinimumBid} kr");
                Console.WriteLine($"Publicerad | {auction.StartDate:yyyy-MM-dd HH:mm}");
                Console.WriteLine($"Slutar     | {auction.EndDate:yyyy-MM-dd HH:mm} (Dagar kvar: {daysLeft})");
                Console.WriteLine();
            }

            Console.Write("Ange AuctionId att följa: ");
            int auctionId = int.Parse(Console.ReadLine() ?? "0");

            _followAuctionService.FollowAuction(
                LoginCheck.CurrentUser.Id,
                auctionId
            );

            Console.WriteLine("Auktionen följs nu.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.ReadLine();
    }

    private void ShowFollowedAuctions()
    {
        Console.Clear();
        Console.WriteLine("=== DINA FÖLJDA AUKTIONER ===");

        if (LoginCheck.CurrentUser != null)
            Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        else
            Console.WriteLine("Ej inloggad");

        Console.WriteLine();

        try
        {
            List<FollowAuction> relations =
                _followAuctionService.GetFollowedAuctionsForUser(
                    LoginCheck.CurrentUser.Id);

            List<Auction> allAuctions =
                _auctionService.GetAllAuctions();

            foreach (FollowAuction relation in relations)
            {
                Auction foundAuction = null;

                foreach (Auction auction in allAuctions)
                {
                    if (auction.Id == relation.AuctionId)
                    {
                        foundAuction = auction;
                        break;
                    }
                }

                if (foundAuction != null)
                {
                    int daysLeft = (foundAuction.EndDate - DateTime.Now).Days;
                    if (daysLeft < 0) daysLeft = 0;

                    Console.WriteLine($"ID: {foundAuction.Id} | {foundAuction.Title}");
                    Console.WriteLine($"Beskrivning | {foundAuction.Description}");
                    Console.WriteLine($"MinstaBud  | {foundAuction.MinimumBid} kr");
                    Console.WriteLine($"Publicerad | {foundAuction.StartDate:yyyy-MM-dd HH:mm}");
                    Console.WriteLine($"Slutar     | {foundAuction.EndDate:yyyy-MM-dd HH:mm} (Dagar kvar: {daysLeft})");
                    Console.WriteLine();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.ReadLine();
    }
}
