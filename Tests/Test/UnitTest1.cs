using Xunit;                               // Ger oss [Fact] och Assert


namespace Test
{
    // Klass som innehåller våra unit tests
    public class UnitTest1
    {
        // Test som kontrollerar att inloggning fungerar med rätt uppgifter
        [Fact]
        public void Login_WithCorrectUsernameAndPassword_ReturnsUser()
        {
            // =======================
            // ARRANGE (förbered test)
            // =======================

            // Skapar ett fejk-repository (låtsas-databas)
            FakeUserRepository fakeRepository = new FakeUserRepository();

            // Skapar en fejkad användare
            User fakeUser = new User
            {
                Id = 1,
                Username = "testuser",
                Password = "1234"
            };

            // Lägger användaren i fake-databasen
            fakeRepository.Add(fakeUser);

            // Skapar UserService och skickar in fake-repository
            UserService userService = new UserService(fakeRepository);

            // =======================
            // ACT (kör koden)
            // =======================

            // Försöker logga in med rätt användarnamn och lösenord
            User? result = userService.Login("testuser", "1234");

            // =======================
            // ASSERT (kontrollera)
            // =======================

            // Kontrollerar att inloggningen lyckades
            Assert.NotNull(result);

            // Kontrollerar att rätt användare returnerades
            Assert.Equal("testuser", result!.Username);
        }
    }

    // =========================================
    // FEJK-REPOSITORY FÖR UNIT TEST
    // =========================================
    // Ersätter databasen i tester
    public class FakeUserRepository : IUserRepository
    {
        // Lista som låtsas vara User-tabellen i databasen
        private List<User> _users = new List<User>();

        // Lägger till en användare i fake-databasen
        public void Add(User user)
        {
            _users.Add(user);
        }

        // Hämtar en användare baserat på Id
        public User? GetById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        // Hämtar en användare baserat på användarnamn
        public User? GetByUsername(string username)
        {
            return _users.FirstOrDefault(u => u.Username == username);
        }

        // Hämtar alla användare
        public List<User> GetAll()
        {
            return _users;
        }
    }
}
