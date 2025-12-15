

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


}
