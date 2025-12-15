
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

        // Skickar user-objektet till databasen
        _userRepository.Add(user);
    }


}
