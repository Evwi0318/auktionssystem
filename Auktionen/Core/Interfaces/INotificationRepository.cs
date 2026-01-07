// Interface som definierar vilka metoder som behövs för att hantera notiser i databasen
public interface INotificationRepository
{
    // Lägger till en ny notis i databasen
    void Add(Notification notification);
    
    // Hämtar alla notiser för en specifik användare
    List<Notification> GetByUserId(int userId);
    
    // Tar bort en notis baserat på användare och auktion
    void RemoveByUserAndAuction(int userId, int auctionId);
    
    // Räknar antalet notiser för en användare
    int CountByUserId(int userId);
    
    // Tar bort alla notiser för stängda auktioner
    void RemoveNotificationsForClosedAuctions(List<int> closedAuctionIds);
}

