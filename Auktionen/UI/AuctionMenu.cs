using System;
using System.Collections.Generic;

public class AuctionMenu
{
    private readonly AuctionService _auctionService;

    public AuctionMenu()
    {
        _auctionService = new AuctionService(new AuctionRepository(new DbConnection()));
    }

    public void Show()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== AUKTIONS-MENY ===");

            if (LoginCheck.CurrentUser != null)
                Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
            else
                Console.WriteLine("Ej inloggad");

            Console.WriteLine();
            Console.WriteLine("1. Visa alla auktioner");
            Console.WriteLine("2. Visa aktiva auktioner");
            Console.WriteLine("3. Skapa auktion");
            Console.WriteLine("4. Visa mina auktioner");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            string choice = Console.ReadLine() ?? string.Empty;

            if (choice == "1")
                ShowAllAuctions();
            else if (choice == "2")
                ShowActiveAuctions();
            else if (choice == "3")
                CreateAuction();
            else if (choice == "4")
                ShowMyAuctions();
            else if (choice == "0")
                return;
        }
    }

    private void ShowAllAuctions()
    {
        Console.Clear();

        try
        {
            List<Auction> auctions = _auctionService.GetAllAuctions();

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
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.ReadLine();
    }

    private void ShowActiveAuctions()
    {
        Console.Clear();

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
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.ReadLine();
    }

    private void ShowMyAuctions()
    {
        Console.Clear();

        if (LoginCheck.CurrentUser == null)
        {
            Console.WriteLine("Du måste vara inloggad.");
            Console.ReadLine();
            return;
        }

        try
        {
            List<Auction> auctions = _auctionService.GetAuctionsCreatedByUser(LoginCheck.CurrentUser.Id);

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
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.ReadLine();
    }

    private void CreateAuction()
    {
        Console.Clear();

        if (LoginCheck.CurrentUser == null)
        {
            Console.WriteLine("Du måste vara inloggad.");
            Console.ReadLine();
            return;
        }

        try
        {
            Console.Write("Titel: ");
            string title = Console.ReadLine() ?? string.Empty;

            Console.Write("Beskrivning: ");
            string description = Console.ReadLine() ?? string.Empty;

            Console.Write("Minimibud: ");
            int minimumBid = int.Parse(Console.ReadLine() ?? "0");

            _auctionService.CreateAuction(LoginCheck.CurrentUser.Id, title, description, minimumBid);

            Console.WriteLine("Auktion skapad.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.ReadLine();
    }
}
