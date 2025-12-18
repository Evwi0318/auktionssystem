using System;
using System.Collections.Generic;

public class UserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public void Register(string username, string password, string email)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Användarnamn får inte vara tomt.");

        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Lösenord får inte vara tomt.");

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("E-post får inte vara tom.");

        User? existingUser = _userRepository.GetByUsername(username);

        if (existingUser != null)
            throw new InvalidOperationException("Användarnamnet är redan upptaget.");

        User user = new User
        {
            Username = username,
            Password = password,
            Email = email,
            CreatedAt = DateTime.Now
        };

        _userRepository.Add(user);
    }

    public User Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Användarnamn krävs.");

        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Lösenord krävs.");

        User? user = _userRepository.GetByUsername(username);

        if (user == null)
            throw new InvalidOperationException("Fel användarnamn eller lösenord.");

        if (user.Password != password)
            throw new InvalidOperationException("Fel användarnamn eller lösenord.");

        return user;
    }

    public List<User> GetAllUsers()
    {
        return _userRepository.GetAll();
    }

    public User GetById(int userId)
    {
        if (userId <= 0)
            throw new ArgumentException("Ogiltigt användar-ID.");

        User? user = _userRepository.GetById(userId);

        if (user == null)
            throw new InvalidOperationException("Användaren hittades inte.");

        return user;
    }
}
