using System;
using System.Collections.Generic;
using System.Linq;

// Service som innehåller regler för betalningar
public class PaymentService
{
    // Repository som pratar med Payment-tabellen i databasen
    private readonly IPaymentRepository _paymentRepository;
    
    // Service för att hantera auktioner
    private readonly AuctionService _auctionService;
    
    // Service för att hantera bud
    private readonly BidService _bidService;

    // Konstruktorn tar emot IPaymentRepository, AuctionService och BidService
    public PaymentService(IPaymentRepository paymentRepository, AuctionService auctionService, BidService bidService)
    {
        // Sparar repositoryt i den privata variabeln så resten av klassen kan använda det
        _paymentRepository = paymentRepository;
        // Sparar AuctionService så vi kan hämta auktioner
        _auctionService = auctionService;
        // Sparar BidService så vi kan hämta bud
        _bidService = bidService;
    }

    // Metod som hämtar alla vunna auktioner för en användare (stängda auktioner där användaren har högsta budet)
    public List<Auction> GetWonAuctions(int userId)
    {
        // Hämtar alla stängda auktioner
        List<Auction> allAuctions = _auctionService.GetAllAuctions();
        
        // Filtrerar ut stängda auktioner där användaren har högsta budet
        List<Auction> wonAuctions = new List<Auction>();
        
        // Loopar igenom alla auktioner
        foreach (Auction auction in allAuctions)
        {
            // Om auktionen är stängd
            if (auction.IsClosed)
            {
                // Hämtar det högsta budet för auktionen
                Bid? highestBid = _bidService.GetHighestBid(auction.Id);
                
                // Om det finns ett högsta bud och användaren har det
                if (highestBid != null && highestBid.UserId == userId)
                {
                    // Kontrollerar om betalningen redan är bekräftad
                    Payment? existingPayment = _paymentRepository.GetByAuctionId(auction.Id);
                    
                    // Om betalningen inte redan är bekräftad, lägg till auktionen
                    if (existingPayment == null)
                    {
                        wonAuctions.Add(auction);
                    }
                }
            }
        }
        
        // Returnerar listan med vunna auktioner som inte är betalda ännu
        return wonAuctions;
    }

    // Metod som bekräftar en betalning för en auktion
    public void ConfirmPayment(int userId, int auctionId)
    {
        // Hämtar auktionen för att kontrollera att användaren verkligen vann
        Auction? auction = _auctionService.GetAuctionById(auctionId);
        
        // Om auktionen inte hittades, avbryt
        if (auction == null)
        {
            return;
        }
        
        // Hämtar det högsta budet för auktionen
        Bid? highestBid = _bidService.GetHighestBid(auctionId);
        
        // Om det inte finns något högsta bud eller användaren inte vann, avbryt
        if (highestBid == null || highestBid.UserId != userId)
        {
            return;
        }
        
        // Kontrollerar om betalningen redan är bekräftad
        Payment? existingPayment = _paymentRepository.GetByAuctionId(auctionId);
        
        // Om betalningen redan är bekräftad, avbryt
        if (existingPayment != null)
        {
            return;
        }
        
        // Skapar ett nytt Payment-objekt
        Payment payment = new Payment
        {
            AuctionId = auctionId,           // Sätter vilken auktion betalningen gäller
            BuyerId = userId,                // Sätter vilken användare som betalar
            Amount = highestBid.Amount,      // Sätter beloppet till det vinnande budet
            PaidAt = DateTime.Now,           // Sätter när betalningen bekräftades till nuvarande tid
            IsPaid = true                    // Markerar att betalningen är bekräftad
        };
        
        // Sparar betalningen i databasen
        _paymentRepository.Create(payment);
    }

    // Metod som hämtar alla bekräftade betalningar för en användare
    public List<Payment> GetPaymentHistory(int userId)
    {
        // Hämtar alla betalningar
        List<Payment> allPayments = _paymentRepository.GetAll();
        
        // Filtrerar ut betalningar för den specifika användaren som är bekräftade
        List<Payment> userPayments = allPayments
            .Where(p => p.BuyerId == userId && p.IsPaid)
            .OrderByDescending(p => p.PaidAt)  // Sorterar med nyaste först
            .ToList();
        
        // Returnerar listan med användarens betalningshistorik
        return userPayments;
    }
}

