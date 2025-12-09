
public interface IUserRepository
{
    // Lägger till en ny användare i databasen
    void Add(User user);

    // Hämtar en användare genom Id (eller null om ingen hittas)
    User? GetById(int id);

    // Hämtar en användare genom användarnamn
    User? GetByUsername(string username);

    // Hämtar alla användare som en lista
    List<User> GetAll();
}

