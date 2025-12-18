
public interface IAuctionRepository
{
    // Lägger till en ny auktion i databasen
    void Add(Auction auction);

    // Hämtar en specifik auktion genom Id
    Auction? GetById(int id);

    // Hämtar alla auktioner
    List<Auction> GetAll();

    // Hämtar alla auktioner där IsClosed = false (Auktionen är Över)
    List<Auction> GetActiveAuctions();

    // Hämtar alla auktioner skapade av en viss användare
    List<Auction> GetByUserId(int userId);

    // Uppdaterar en auktion i databasen
    void Update(Auction auction);

}

