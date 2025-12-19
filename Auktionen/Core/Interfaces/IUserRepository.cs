
public interface IUserRepository
{
    void Add(User user);

    User? GetById(int id);

    User? GetByUsername(string username);

    List<User> GetAll();
}

