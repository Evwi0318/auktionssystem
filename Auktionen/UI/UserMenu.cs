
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
            
            Console.WriteLine("1. Registrera användare");
            Console.WriteLine("2. Logga in");
            Console.WriteLine("3. Visa alla användare");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            // Läser användarens val, om användaren bara trycker Enter får vi en tom sträng
            string choice = Console.ReadLine() ?? string.Empty;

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
        // Rensar skärmen när användaren valt att registrera sig
        Console.Clear();

        // Läser in användarnamn och ser till att det inte är tomt
        string username;
        do
        {
            Console.Write("Användarnamn: ");
            username = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(username))
            {
                Console.WriteLine("Användarnamn får inte vara tomt. Försök igen.");
            }
        } while (string.IsNullOrWhiteSpace(username));

        // Läser in lösenord och ser till att det inte är tomt
        string password;
        do
        {
            Console.Write("Lösenord: ");
            password = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Lösenord får inte vara tomt. Försök igen.");
            }
        } while (string.IsNullOrWhiteSpace(password));

        // Läser in email och ser till att det inte är tomt
        string email;
        do
        {
            Console.Write("Email: ");
            email = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("Email får inte vara tom. Försök igen.");
            }
        } while (string.IsNullOrWhiteSpace(email));

        // Skickar informationen till UserService som sedan använder UserRepository
        _userService.Register(username, password, email);

        Console.WriteLine("Användare skapad! Tryck Enter...");
        Console.ReadLine(); // Pausar så användaren hinner läsa
    }


    // Metod som loggar in användaren
    private void LoginUser()
    {
        // Rensar skärmen när användaren valt att logga in
        Console.Clear();

        // Läser in användarnamn och ser till att det inte är tomt
        string username;
        do
        {
            Console.Write("Användarnamn: ");
            username = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(username))
            {
                Console.WriteLine("Användarnamn får inte vara tomt. Försök igen.");
            }
        } while (string.IsNullOrWhiteSpace(username));

        // Läser in lösenord och ser till att det inte är tomt
        string password;
        do
        {
            Console.Write("Lösenord: ");
            password = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Lösenord får inte vara tomt. Försök igen.");
            }
        } while (string.IsNullOrWhiteSpace(password));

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
        // Rensar skärmen när användaren valt att visa alla användare
        Console.Clear();

        // Hämtar alla användare från UserService
        var allUsers = _userService.GetAllUsers();

        // Rubrik för vyn
        Console.WriteLine("=== ALLA ANVÄNDARE ===");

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

        // Loopar igenom listan och skriver ut varje användare rad för rad
        foreach (var user in allUsers)
        {
            Console.WriteLine($"ID : {user.Id}");
            Console.WriteLine($"Användarnamn: {user.Username}");
            Console.WriteLine($"Email : {user.Email}");
            Console.WriteLine(); // Tom rad mellan användare
        }

        Console.WriteLine("Tryck Enter...");
        Console.ReadLine(); // Pausar
    }
}
