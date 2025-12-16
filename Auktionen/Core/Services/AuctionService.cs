
// Service som innehåller regler för användare
public class AuctionService
{
    // Repository för att prata med databasen
    private readonly IAuctionRepository _auctionRepository;

    // Konstruktorn tar emot ett repository så vi kan använda det i metoderna
    public AuctionService(IAuctionRepository auctionRepository)
    {
        _auctionRepository = auctionRepository;
    }

    // Hämtar alla auktioner som den inloggade användaren har skapat
    public List<Auction> GetAuctionsCreatedByUser(int userId)
    {
        return _auctionRepository.GetByUserId(userId);
    }

    // Hämtar alla auktioner
    public List<Auction> GetAllAuctions()
    {
        return _auctionRepository.GetAll();
    }

    // Hämtar alla aktiva auktioner
    public List<Auction> GetActiveAuctions()
    {
        return _auctionRepository.GetActiveAuctions();
    }






}