using System;

// Klass som visar huvudmenyn för användaren
public class MainMenu
{
    // Service för att följa auktioner
    private readonly FollowAuctionService _followAuctionService;

    private readonly AuctionService _auctionService;

    // Service för att hantera notiser
    private readonly NotificationService? _notificationService;

    // Konstruktor för MainMenu
    public MainMenu(FollowAuctionService followAuctionService, AuctionService auctionService, NotificationService? notificationService = null)
    {
        _followAuctionService = followAuctionService;

        // Sparar AuctionService
        _auctionService = auctionService;
        
        // Sparar NotificationService om det finns
        _notificationService = notificationService;
    }

    // Visar menyn i en loop så användaren kan välja flera saker
    public void Show()
    {
        while (true)
        {
            Console.Clear();  // Rensar skärmen
            Console.WriteLine("=== AUKTIONEN ===");
            
            // Visar inloggningsstatus under rubriken
            if (LoginCheck.CurrentUser != null)
            {
                Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
            }
            else
            {
                Console.WriteLine("Ej inloggad");
            }
            Console.WriteLine();
            
            // Visar antal notiser om användaren är inloggad
            if (LoginCheck.CurrentUser != null && _notificationService != null)
            {
                // Räknar antalet notiser för den inloggade användaren
                int notificationCount = _notificationService.GetNotificationCount(LoginCheck.CurrentUser.Id);
                
                // Om det finns notiser, visa antalet
                if (notificationCount > 0)
                {
                    // Skriver ut antalet notiser
                    Console.WriteLine($"N. NOTISER ({notificationCount})");
                }
            }
            
            Console.WriteLine("1. Användare");
            Console.WriteLine("2. Auktioner");
            Console.WriteLine("3. Följa Auktioner");
            Console.WriteLine("4. Bud");
            Console.WriteLine("5. Betalningar");
            Console.WriteLine("0. Avsluta");
            Console.Write("Välj ett alternativ: ");

            // Läser användarens val, om användaren bara trycker Enter får vi en tom sträng
            string choice = Console.ReadLine() ?? string.Empty;  // Läser användarens val

            // Kontrollerar om användaren valde notiser (N eller n)
            if ((choice.ToLower() == "n") && LoginCheck.CurrentUser != null)
            {
                // Öppnar NotificationMenu
                NotificationMenu notificationMenu = new NotificationMenu();
                notificationMenu.Show();
            }
            else if (choice == "1")
            {
                UserMenu usermenu = new UserMenu();
                usermenu.Show();

            }
            else if (choice == "2")
            {
                AuctionMenu auctionmenu = new AuctionMenu();
                auctionmenu.Show();


            }
            else if (choice == "3")
            {
                FollowAuctionMenu followMenu = new FollowAuctionMenu(_followAuctionService, _auctionService);

                followMenu.Show();



            }
            else if (choice == "4")
            {
                BidMenu bidMenu = new BidMenu();
                bidMenu.Show();


            }
            else if (choice == "5")
            {
                PaymentMenu paymentMenu = new PaymentMenu();
                paymentMenu.Show();


            }
            else if (choice == "0")
            {
                return;

            }
            else
            {
                Console.WriteLine("Felaktigt val, tryck Enter...");
                Console.ReadLine();

            }

        }

    }
}
