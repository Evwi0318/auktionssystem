// Entitet som representerar en notis i systemet
public class Notification
{
    // Unikt Id för notisen
    public int Id { get; set; }
    
    // Id för användaren som ska få notisen
    public int UserId { get; set; }
    
    // Id för auktionen som notisen gäller
    public int AuctionId { get; set; }
    
    // Meddelandet som ska visas i notisen
    public string Message { get; set; } = string.Empty;
    
    // När notisen skapades
    public DateTime CreatedAt { get; set; }
}

