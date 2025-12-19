
public class Payment
{
    public int Id { get; set; }
    public int AuctionId { get; set; }
    public int BuyerId { get; set; }

    public int Amount { get; set; }
    public DateTime PaidAt { get; set; }
    public bool IsPaid { get; set; }

}

