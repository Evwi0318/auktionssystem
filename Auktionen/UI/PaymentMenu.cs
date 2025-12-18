using System;
using System.Collections.Generic;

public class PaymentMenu
{
    private readonly PaymentService _paymentService;
    private readonly AuctionService _auctionService;
    private readonly BidService _bidService;

    public PaymentMenu()
    {
        DbConnection dbConnection = new DbConnection();

        PaymentRepository paymentRepository = new PaymentRepository(dbConnection);
        AuctionRepository auctionRepository = new AuctionRepository(dbConnection);
        BidRepository bidRepository = new BidRepository(dbConnection);

        _auctionService = new AuctionService(auctionRepository);
        _bidService = new BidService(bidRepository);
        _paymentService = new PaymentService(paymentRepository, _auctionService, _bidService);
    }

    public void Show()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== BETALNINGS-MENY ===");

            if (LoginCheck.CurrentUser != null)
                Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
            else
                Console.WriteLine("Ej inloggad");

            Console.WriteLine();
            Console.WriteLine("1. Bekräfta betalning");
            Console.WriteLine("2. Visa betalningshistorik");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            string choice = Console.ReadLine() ?? string.Empty;

            if (choice == "1")
                ConfirmPayment();
            else if (choice == "2")
                ShowPaymentHistory();
            else if (choice == "0")
                return;
            else
            {
                Console.WriteLine("Fel val, tryck Enter...");
                Console.ReadLine();
            }
        }
    }

    private void ConfirmPayment()
    {
        Console.Clear();
        Console.WriteLine("=== BEKRÄFTA BETALNING ===");

        if (LoginCheck.CurrentUser != null)
            Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        else
            Console.WriteLine("Ej inloggad");

        Console.WriteLine();

        try
        {
            List<Auction> wonAuctions =
                _paymentService.GetWonAuctions(LoginCheck.CurrentUser.Id);

            foreach (Auction auction in wonAuctions)
            {
                Bid highestBid = _bidService.GetHighestBid(auction.Id);

                Console.WriteLine($"ID: {auction.Id}");
                Console.WriteLine(auction.Title);
                Console.WriteLine($"Vinnande bud: {highestBid.Amount} kr");
                Console.WriteLine();
            }

            Console.Write("Ange AuktionID: ");
            int auctionId = int.Parse(Console.ReadLine() ?? "0");

            _paymentService.ConfirmPayment(LoginCheck.CurrentUser.Id, auctionId);

            Console.WriteLine("TACK, BETALNINGEN ÄR BEKRÄFTAD!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.ReadLine();
    }

    private void ShowPaymentHistory()
    {
        Console.Clear();
        Console.WriteLine("=== BETALNINGSHISTORIK ===");

        if (LoginCheck.CurrentUser != null)
            Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        else
            Console.WriteLine("Ej inloggad");

        Console.WriteLine();

        try
        {
            List<Payment> payments =
                _paymentService.GetPaymentHistory(LoginCheck.CurrentUser.Id);

            foreach (Payment payment in payments)
            {
                Auction auction =
                    _auctionService.GetAuctionById(payment.AuctionId);

                Console.WriteLine($"Auktion: {auction.Title}");
                Console.WriteLine($"Belopp: {payment.Amount} kr");
                Console.WriteLine($"Betald: {payment.PaidAt:yyyy-MM-dd HH:mm}");
                Console.WriteLine();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine("Tryck Enter...");
        Console.ReadLine();
    }
}
