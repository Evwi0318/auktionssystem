using System;

// Huvudmeny för allt som har med budgivning att göra
public class BidMenu
{
    // Service som håller reglerna för budgivning
    private readonly BidService _bidService;

    // Service som hämtar information om auktioner
    private readonly AuctionService _auctionService;

    // Service som hämtar information om användare
    private readonly UserService _userService;

    // Service som hanterar notiser
    private readonly NotificationService? _notificationService;

    // Handler för att lägga bud
    private readonly PlaceBidHandler _placeBidHandler;

    // Handler för att visa budhistorik
    private readonly ShowBidHistoryHandler _showBidHistoryHandler;

    // Konstruktorn – körs när BidMenu skapas
    public BidMenu()
    {
        // Skapar en ny databaskoppling
        DbConnection dbConnection = new DbConnection();

        // Skapar ett BidRepository och skickar in databaskopplingen
        BidRepository bidRepository = new BidRepository(dbConnection);

        // Skapar ett AuctionRepository för att kunna hämta auktioner
        AuctionRepository auctionRepository = new AuctionRepository(dbConnection);

        // Skapar AuctionService och skickar in AuctionRepository
        _auctionService = new AuctionService(auctionRepository);

        // Skapar ett UserRepository för att kunna hämta användare
        UserRepository userRepository = new UserRepository(dbConnection);

        // Skapar UserService och skickar in UserRepository
        _userService = new UserService(userRepository);

        // Skapar ett NotificationRepository för att kunna hantera notiser
        NotificationRepository notificationRepository = new NotificationRepository(dbConnection);

        // Skapar NotificationService och skickar in NotificationRepository och UserService
        _notificationService = new NotificationService(notificationRepository, _userService);

        // Skapar BidService och skickar in BidRepository, NotificationService och AuctionService
        _bidService = new BidService(bidRepository, _notificationService, _auctionService);

        // Skapar handlers och skickar in de services de behöver
        _placeBidHandler = new PlaceBidHandler(_bidService, _auctionService, _notificationService);
        _showBidHistoryHandler = new ShowBidHistoryHandler(_bidService, _auctionService, _userService);
    }

    // Visar menyn i en loop
    public void Show()
    {
        while (true) // Gör att menyn visas igen efter varje val
        {
            Console.Clear(); // Rensar skärmen
            Console.WriteLine("=== BUD-MENY ===");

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

            Console.WriteLine("1. Lägg bud");
            Console.WriteLine("2. Visa budhistorik för auktion");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            // Läser användarens val, om användaren bara trycker Enter får vi en tom sträng
            string choice = Console.ReadLine() ?? string.Empty; // Läser användarens val

            if (choice == "1")
            {
                // Anropar handler som hanterar att lägga ett bud
                _placeBidHandler.Handle();
            }
            else if (choice == "2")
            {
                // Anropar handler som visar budhistorik för en auktion
                _showBidHistoryHandler.Handle();
            }
            else if (choice == "0")
            {
                return; // Går tillbaka till huvudmenyn
            }
            else
            {
                Console.WriteLine("Fel val, tryck Enter...");
                Console.ReadLine(); // Pausar
            }
        }
    }
}
