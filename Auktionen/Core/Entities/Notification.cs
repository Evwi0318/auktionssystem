public class Notification
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    
    public int AuctionId { get; set; }
    
    public string Message { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; }
}

