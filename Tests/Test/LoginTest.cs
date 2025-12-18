using Xunit;
using System.Collections.Generic;

namespace Test
{
    public class LoginTest
    {
        [Fact]
        public void Login_ReturnsUser_WhenCredentialsAreCorrect()
        {
            FakeUserRepository repo = new FakeUserRepository();
            UserService service = new UserService(repo);

            repo.Add(new User { Id = 1, Username = "test", Password = "1234" });

            var result = service.Login("test", "1234");

            Assert.NotNull(result);
        }
    }

    public class FakeUserRepository : IUserRepository
    {
        private readonly List<User> _users = new();

        public void Add(User user)
        {
            _users.Add(user);
        }

        public User? GetById(int id)
        {
            foreach (var user in _users)
                if (user.Id == id)
                    return user;

            return null;
        }

        public User? GetByUsername(string username)
        {
            foreach (var user in _users)
                if (user.Username == username)
                    return user;

            return null;
        }

        public List<User> GetAll()
        {
            return _users;
        }
    }
}
