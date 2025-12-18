using System.Collections.Generic;

// Service som innehåller regler för notiser
public class NotificationService
{
    // Repository som pratar med Notification-tabellen i databasen
    private readonly INotificationRepository _notificationRepository;
    
    // Service för att hämta användarinformation
    private readonly UserService _userService;

    // Konstruktorn tar emot ett INotificationRepository och UserService så vi kan använda dem i metoderna
    public NotificationService(INotificationRepository notificationRepository, UserService userService)
    {
        // Sparar repositoryt i den privata variabeln så resten av klassen kan använda det
        _notificationRepository = notificationRepository;
        // Sparar UserService så vi kan hämta användarnamn
        _userService = userService;
    }

    // Metod som skapar en notis när en användare blir överbudad
    public void CreateOutbidNotification(int userId, int auctionId, string auctionTitle)
    {
        // Hämtar användaren för att få användarnamnet
        var user = _userService.GetById(userId);
        
        // Hämtar användarnamnet, eller "Användare" om användaren inte hittas
        string username = user?.Username ?? "Användare";
        
        // Skapar ett Notification-objekt med information om att användaren blivit överbudad
        Notification notification = new Notification
        {
            UserId = userId,                    // Sätter vilken användare som ska få notisen
            AuctionId = auctionId,              // Sätter vilken auktion notisen gäller
            Message = $"Hej {username}, du har blivit överbudad på auktionen {auctionTitle} Id:{auctionId} ,  Lägg Gärna ett nytt bud !!",  // Skapar meddelandet
            CreatedAt = System.DateTime.Now      // Sätter när notisen skapades till nuvarande tid
        };

        // Skickar notisen till repositoryt som sparar den i databasen
        _notificationRepository.Add(notification);
    }

    // Metod som hämtar alla notiser för en användare
    public List<Notification> GetNotificationsByUserId(int userId)
    {
        // Anropar repositoryt som hämtar alla notiser för användaren
        List<Notification> notifications = _notificationRepository.GetByUserId(userId);

        // Returnerar listan med notiser (kan vara tom om inga notiser finns)
        return notifications;
    }

    // Metod som tar bort notiser för en användare och auktion
    public void RemoveNotificationByUserAndAuction(int userId, int auctionId)
    {
        // Anropar repositoryt som tar bort notisen från databasen
        _notificationRepository.RemoveByUserAndAuction(userId, auctionId);
    }

    // Metod som räknar antalet notiser för en användare
    public int GetNotificationCount(int userId)
    {
        // Anropar repositoryt som räknar antalet notiser
        int count = _notificationRepository.CountByUserId(userId);

        // Returnerar antalet notiser
        return count;
    }

    // Metod som skapar en notis när en användare vinner en auktion
    public void CreateWinNotification(int userId, int auctionId, string auctionTitle, int winningAmount)
    {
        // Hämtar användaren för att få användarnamnet
        var user = _userService.GetById(userId);
        
        // Hämtar användarnamnet, eller "Användare" om användaren inte hittas
        string username = user?.Username ?? "Användare";
        
        // Skapar ett Notification-objekt med information om att användaren vunnit auktionen
        Notification notification = new Notification
        {
            UserId = userId,                    // Sätter vilken användare som ska få notisen
            AuctionId = auctionId,              // Sätter vilken auktion notisen gäller
            Message = $"Grattis {username}! Du har vunnit auktionen {auctionTitle} Id:{auctionId} med budet {winningAmount} kr!",  // Skapar meddelandet
            CreatedAt = System.DateTime.Now      // Sätter när notisen skapades till nuvarande tid
        };

        // Skickar notisen till repositoryt som sparar den i databasen
        _notificationRepository.Add(notification);
    }

    // Metod som rensar notiser för stängda auktioner
    public void RemoveNotificationsForClosedAuctions(List<int> closedAuctionIds)
    {
        // Anropar repositoryt som tar bort notiser för stängda auktioner
        _notificationRepository.RemoveNotificationsForClosedAuctions(closedAuctionIds);
    }
}

