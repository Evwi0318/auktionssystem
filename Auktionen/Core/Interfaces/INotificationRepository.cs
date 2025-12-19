public interface INotificationRepository
{
    void Add(Notification notification);
    
    List<Notification> GetByUserId(int userId);
    
    void RemoveByUserAndAuction(int userId, int auctionId);
    
    int CountByUserId(int userId);
    
    void RemoveNotificationsForClosedAuctions(List<int> closedAuctionIds);
}

