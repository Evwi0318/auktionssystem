using System;
using System.Collections.Generic;

// Service som innehåller regler för betalningar
public class PaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly AuctionService _auctionService;
    private readonly BidService _bidService;

    public PaymentService(
        IPaymentRepository paymentRepository,
        AuctionService auctionService,
        BidService bidService)
    {
        _paymentRepository = paymentRepository;
        _auctionService = auctionService;
        _bidService = bidService;
    }

    public List<Auction> GetWonAuctions(int userId)
    {
        if (userId <= 0)
            throw new ArgumentException("Ogiltig användare.");

        List<Auction> allAuctions = _auctionService.GetAllAuctions();
        List<Auction> wonAuctions = new List<Auction>();

        foreach (Auction auction in allAuctions)
        {
            if (!auction.IsClosed)
                continue;

            Bid? highestBid = _bidService.GetHighestBid(auction.Id);

            if (highestBid == null)
                continue;

            if (highestBid.UserId != userId)
                continue;

            Payment? existingPayment =
                _paymentRepository.GetByAuctionId(auction.Id);

            if (existingPayment == null)
            {
                wonAuctions.Add(auction);
            }
        }

        return wonAuctions;
    }

    public void ConfirmPayment(int userId, int auctionId)
    {
        if (userId <= 0)
            throw new ArgumentException("Ogiltig användare.");

        if (auctionId <= 0)
            throw new ArgumentException("Ogiltig auktion.");

        Auction auction = _auctionService.GetAuctionById(auctionId);

        if (!auction.IsClosed)
            throw new InvalidOperationException("Auktionen är inte avslutad.");

        Bid? highestBid = _bidService.GetHighestBid(auctionId);

        if (highestBid == null)
            throw new InvalidOperationException("Inget vinnande bud finns.");

        if (highestBid.UserId != userId)
            throw new InvalidOperationException("Du vann inte denna auktion.");

        Payment? existingPayment =
            _paymentRepository.GetByAuctionId(auctionId);

        if (existingPayment != null)
            throw new InvalidOperationException("Betalningen är redan bekräftad.");

        Payment payment = new Payment
        {
            AuctionId = auctionId,
            BuyerId = userId,
            Amount = highestBid.Amount,
            PaidAt = DateTime.Now,
            IsPaid = true
        };

        _paymentRepository.Create(payment);
    }

    public List<Payment> GetPaymentHistory(int userId)
    {
        if (userId <= 0)
            throw new ArgumentException("Ogiltig användare.");

        List<Payment> allPayments = _paymentRepository.GetAll();
        List<Payment> userPayments = new List<Payment>();

        foreach (Payment payment in allPayments)
        {
            if (payment.BuyerId == userId && payment.IsPaid)
            {
                userPayments.Add(payment);
            }
        }

        userPayments.Sort((a, b) => b.PaidAt.CompareTo(a.PaidAt));

        return userPayments;
    }
}
