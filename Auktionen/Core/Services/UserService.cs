
// Service som innehåller regler för användare
public class UserService
{
    // Repository för att prata med databasen
    private readonly IUserRepository _userRepository;

    // Konstruktorn tar emot ett repository så vi kan använda det i metoderna
    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    // Metod för att skapa en ny användare
    public void Register(string username, string password, string email)
    {
        // Skapar ett User-objekt
        var user = new User
        {
            Username = username,
            Password = password,
            Email = email,
            CreatedAt = DateTime.Now
        };

        // Skickar user objektet till databasen
        _userRepository.Add(user);
    }

    // Metod för att logga in användare
    public User? Login(string username, string password)
    {
        // Hämtar användare från databasen baserat på username
        var user = _userRepository.GetByUsername(username);

        // Om användaren inte finns returnera null
        if (user == null)
            return null;

        // Om lösenordet inte matchar  returnera null
        if (user.Password != password)
            return null;

        // Annars har vi lyckats logga in
        return user;
    }


    // Metod för att hämta alla användare
    public List<User> GetAllUsers()
    {
        return _userRepository.GetAll();
    }

    // Metod för att hämta en användare genom Id
    public User? GetById(int id)
    {
        // Anropar repositoryt som hämtar användaren från databasen
        return _userRepository.GetById(id);
    }


}
