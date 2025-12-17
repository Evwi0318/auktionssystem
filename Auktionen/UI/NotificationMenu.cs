using System;
using System.Collections.Generic;

// Meny för att visa notiser
public class NotificationMenu
{
    // Service som hanterar notiser
    private readonly NotificationService _notificationService;

    // Konstruktorn – körs när NotificationMenu skapas
    public NotificationMenu()
    {
        // Skapar en ny databaskoppling
        DbConnection dbConnection = new DbConnection();

        // Skapar ett UserRepository för att kunna hämta användare
        UserRepository userRepository = new UserRepository(dbConnection);

        // Skapar UserService och skickar in UserRepository
        UserService userService = new UserService(userRepository);

        // Skapar ett NotificationRepository för att kunna hantera notiser
        NotificationRepository notificationRepository = new NotificationRepository(dbConnection);

        // Skapar NotificationService och skickar in NotificationRepository och UserService
        _notificationService = new NotificationService(notificationRepository, userService);
    }

    // Visar menyn med alla notiser
    public void Show()
    {
        // Rensar skärmen så vi får en tydlig vy
        Console.Clear();

        // Kontrollerar om någon är inloggad
        if (LoginCheck.CurrentUser == null)
        {
            // Informerar att användaren måste vara inloggad
            Console.WriteLine("Du måste vara inloggad för att se notiser.");
            // Väntar på Enter innan vi går tillbaka
            Console.ReadLine();
            // Avslutar metoden om ingen är inloggad
            return;
        }

        // Skriver ut rubrik för vyn
        Console.WriteLine("=== NOTISER ===");

        // Visar inloggningsstatus under rubriken
        Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        // Skriver ut en tom rad för att skapa mellanrum
        Console.WriteLine();

        // Hämtar alla notiser för den inloggade användaren
        List<Notification> notifications = _notificationService.GetNotificationsByUserId(LoginCheck.CurrentUser.Id);

        // Om det inte finns några notiser
        if (notifications.Count == 0)
        {
            // Informerar att det inte finns några notiser
            Console.WriteLine("Du har inga notiser.");
        }
        else
        {
            // Loopar igenom alla notiser och visar dem
            foreach (Notification notification in notifications)
            {
                // Skriver ut meddelandet från notisen
                Console.WriteLine(notification.Message);
                // Skriver ut en tom rad för att separera notiserna visuellt
                Console.WriteLine();
            }
        }

        // Skriver ut en tom rad för tydlighet
        Console.WriteLine();
        // Väntar på att användaren trycker Enter innan vi går tillbaka till menyn
        Console.WriteLine("Tryck Enter för att gå tillbaka...");
        Console.ReadLine();
    }
}

