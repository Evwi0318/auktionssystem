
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

    // Hämtar en auktion genom Id
    public Auction? GetAuctionById(int id)
    {
        // Anropar repositoryt som hämtar auktionen från databasen
        return _auctionRepository.GetById(id);
    }

    // Skapar en ny auktion
    public void CreateAuction(int userId, string title, string description, int minimumBid)
    {
        var auction = new Auction
        {
            UserId = userId,
            Title = title,
            Description = description,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7),
            MinimumBid = minimumBid,
            IsClosed = false
        };

        _auctionRepository.Add(auction);
    }

    // Uppdaterar en auktion i databasen
    public void UpdateAuction(Auction auction)
    {
        // Anropar repositoryt som uppdaterar auktionen i databasen
        _auctionRepository.Update(auction);
    }

    // Hämtar alla auktioner som ska stängas (EndDate har passerat men IsClosed är fortfarande false)
    public List<Auction> GetAuctionsToClose()
    {
        // Hämtar alla auktioner
        List<Auction> allAuctions = _auctionRepository.GetAll();
        
        // Filtrerar ut auktioner som ska stängas (EndDate har passerat och IsClosed är false)
        List<Auction> auctionsToClose = allAuctions
            .Where(a => !a.IsClosed && a.EndDate <= DateTime.Now)
            .ToList();
        
        // Returnerar listan med auktioner som ska stängas
        return auctionsToClose;
    }






}