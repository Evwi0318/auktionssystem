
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
            Console.WriteLine("3. Visa alla användare");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                RegisterUser();

            }
            else if (choice == "2")
            {
                LoginUser();

            }
            else if (choice == "3")
            {
                ShowUsers();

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


    // Metod som loggar in användaren
    private void LoginUser()
    {
        Console.Write("Användarnamn: ");
        string username = Console.ReadLine();

        Console.Write("Lösenord: ");
        string password = Console.ReadLine();

        // Försöker logga in via UserService
        var user = _userService.Login(username, password);

        if (user == null)
        {
            Console.WriteLine("Fel användarnamn eller lösenord!");
        }
        else
        {
            // Sparar den inloggade användaren så resten av programmet vet vem som är inloggad
            LoginCheck.CurrentUser = user;

            Console.WriteLine("Inloggad som " + user.Username);
        }

        Console.ReadLine(); // Pausar
    }


    // Metod som visar alla användare i databasen
    private void ShowUsers()
    {
        // Hämtar alla användare från UserService
        var allUsers = _userService.GetAllUsers();

        // Loopar igenom listan och skriver ut varje användare
        foreach (var user in allUsers)
        {
            Console.WriteLine($"{user.Id} - {user.Username} - {user.Email}");
        }

        Console.WriteLine("Tryck Enter...");
        Console.ReadLine(); // Pausar
    }
}
