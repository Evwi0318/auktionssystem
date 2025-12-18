public class UserMenu
{
    private readonly UserService _userService;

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

            if (LoginCheck.CurrentUser != null)
                Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
            else
                Console.WriteLine("Ej inloggad");

            Console.WriteLine();
            Console.WriteLine("1. Registrera användare");
            Console.WriteLine("2. Logga in");
            Console.WriteLine("3. Visa alla användare");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            string choice = Console.ReadLine() ?? string.Empty;

            if (choice == "1")
                RegisterUser();
            else if (choice == "2")
                LoginUser();
            else if (choice == "3")
                ShowUsers();
            else if (choice == "0")
                return;
            else
            {
                Console.WriteLine("Felaktigt val, tryck Enter...");
                Console.ReadLine();
            }
        }
    }

    private void RegisterUser()
    {
        Console.Clear();

        Console.Write("Användarnamn: ");
        string username = Console.ReadLine() ?? string.Empty;

        Console.Write("Lösenord: ");
        string password = Console.ReadLine() ?? string.Empty;

        Console.Write("Email: ");
        string email = Console.ReadLine() ?? string.Empty;

        try
        {
            _userService.Register(username, password, email);
            Console.WriteLine("Användare skapad!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.ReadLine();
    }

    private void LoginUser()
    {
        Console.Clear();

        Console.Write("Användarnamn: ");
        string username = Console.ReadLine() ?? string.Empty;

        Console.Write("Lösenord: ");
        string password = Console.ReadLine() ?? string.Empty;

        try
        {
            User user = _userService.Login(username, password);
            LoginCheck.CurrentUser = user;
            Console.WriteLine("Inloggad som " + user.Username);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.ReadLine();
    }

    private void ShowUsers()
    {
        Console.Clear();

        Console.WriteLine("=== ALLA ANVÄNDARE ===");

        if (LoginCheck.CurrentUser != null)
            Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
        else
            Console.WriteLine("Ej inloggad");

        Console.WriteLine();

        try
        {
            List<User> users = _userService.GetAllUsers();

            foreach (User user in users)
            {
                Console.WriteLine($"ID: {user.Id}");
                Console.WriteLine($"Användarnamn: {user.Username}");
                Console.WriteLine($"Email: {user.Email}");
                Console.WriteLine();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine("Tryck Enter...");
        Console.ReadLine();
    }
}
