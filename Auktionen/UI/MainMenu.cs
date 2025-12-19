using System;

public class MainMenu
{
    private readonly FollowAuctionService _followAuctionService;

    private readonly AuctionService _auctionService;

    private readonly NotificationService? _notificationService;

    public MainMenu(FollowAuctionService followAuctionService, AuctionService auctionService, NotificationService? notificationService = null)
    {
        _followAuctionService = followAuctionService;

        _auctionService = auctionService;
        
        _notificationService = notificationService;
    }

    public void Show()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== AUKTIONEN ===");
            
            if (LoginCheck.CurrentUser != null)
            {
                Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
            }
            else
            {
                Console.WriteLine("Ej inloggad");
            }
            Console.WriteLine();
            
            if (LoginCheck.CurrentUser != null && _notificationService != null)
            {
                int notificationCount = _notificationService.GetNotificationCount(LoginCheck.CurrentUser.Id);
                
                if (notificationCount > 0)
                {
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

            string choice = Console.ReadLine() ?? string.Empty;

            if ((choice.ToLower() == "n") && LoginCheck.CurrentUser != null)
            {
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
