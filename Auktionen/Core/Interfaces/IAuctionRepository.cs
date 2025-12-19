
public interface IAuctionRepository
{
    void Add(Auction auction);

    Auction? GetById(int id);

    List<Auction> GetAll();

    List<Auction> GetActiveAuctions();

    List<Auction> GetByUserId(int userId);

    void Update(Auction auction);

}

