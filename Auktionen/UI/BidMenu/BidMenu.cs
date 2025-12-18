using System;

public class BidMenu
{
    private readonly BidService _bidService;
    private readonly AuctionService _auctionService;
    private readonly UserService _userService;
    private readonly NotificationService? _notificationService;

    private readonly PlaceBidHandler _placeBidHandler;
    private readonly ShowBidHistoryHandler _showBidHistoryHandler;

    public BidMenu()
    {
        DbConnection dbConnection = new DbConnection();

        BidRepository bidRepository = new BidRepository(dbConnection);
        AuctionRepository auctionRepository = new AuctionRepository(dbConnection);
        UserRepository userRepository = new UserRepository(dbConnection);
        NotificationRepository notificationRepository = new NotificationRepository(dbConnection);

        _auctionService = new AuctionService(auctionRepository);
        _userService = new UserService(userRepository);
        _notificationService = new NotificationService(notificationRepository, _userService);

        _bidService = new BidService(
            bidRepository,
            _notificationService,
            _auctionService
        );

        _placeBidHandler = new PlaceBidHandler(
            _bidService,
            _auctionService,
            _notificationService
        );

        _showBidHistoryHandler = new ShowBidHistoryHandler(
            _bidService,
            _auctionService,
            _userService
        );
    }

    public void Show()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== BUD-MENY ===");

            if (LoginCheck.CurrentUser != null)
                Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
            else
                Console.WriteLine("Ej inloggad");

            Console.WriteLine();
            Console.WriteLine("1. Lägg bud");
            Console.WriteLine("2. Visa budhistorik för auktion");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Val: ");

            string choice = Console.ReadLine() ?? string.Empty;

            if (choice == "1")
                _placeBidHandler.Handle();
            else if (choice == "2")
                _showBidHistoryHandler.Handle();
            else if (choice == "0")
                return;
            else
            {
                Console.WriteLine("Fel val");
                Console.ReadLine();
            }
        }
    }
}
