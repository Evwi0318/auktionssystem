
public class UserMenu
{

    // Service som hanterar regler/logik för användare
    private readonly UserService _userService;

    // Konstruktorn – körs när UserMenu skapas
    // Här skapar vi UserService och ger den ett UserRepository som pratar med databasen
    public UserMenu()
    {
        _userService = new UserService(new UserRepository(new DbConnection()));
    }


    public void Show()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== ANVÄNDAR-MENY ===");
            Console.WriteLine("1. Registrera användare");
            Console.WriteLine("2. Logga in");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                RegisterUser();

            }
            else if (choice == "2")
            {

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


    // Metod som registrerar en ny användare
    private void RegisterUser()
    {
        Console.Write("Användarnamn: ");
        string username = Console.ReadLine();

        Console.Write("Lösenord: ");
        string password = Console.ReadLine();

        Console.Write("Email: ");
        string email = Console.ReadLine();

        // Skickar informationen till UserService som sedan använder UserRepository
        _userService.Register(username, password, email);

        Console.WriteLine("Användare skapad! Tryck Enter...");
        Console.ReadLine(); // Pausar så användaren hinner läsa
    }
}
