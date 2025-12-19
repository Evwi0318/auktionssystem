public class AuctionService
{
    private readonly IAuctionRepository _auctionRepository;

    public AuctionService(IAuctionRepository auctionRepository)
    {
        _auctionRepository = auctionRepository;
    }

    public List<Auction> GetAuctionsCreatedByUser(int userId)
    {
        if (userId <= 0)
            throw new ArgumentException("Ogiltigt användar-ID");

        return _auctionRepository.GetByUserId(userId);
    }

    public List<Auction> GetAllAuctions()
    {
        return _auctionRepository.GetAll();
    }

    public List<Auction> GetActiveAuctions()
    {
        return _auctionRepository.GetActiveAuctions();
    }

    public Auction GetAuctionById(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Ogiltigt auktion-ID");

        Auction auction = _auctionRepository.GetById(id);

        if (auction == null)
            throw new InvalidOperationException("Auktionen hittades inte");

        return auction;
    }

    public void CreateAuction(int userId, string title, string description, int minimumBid)
    {
        if (userId <= 0)
            throw new ArgumentException("Ogiltigt användar-ID");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Titel krävs");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Beskrivning krävs");

        if (minimumBid <= 0)
            throw new ArgumentException("Minimibud måste vara större än 0");

        Auction auction = new Auction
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

    public void UpdateAuction(Auction auction)
    {
        if (auction == null)
            throw new ArgumentNullException(nameof(auction));

        _auctionRepository.Update(auction);
    }

    public List<Auction> GetAuctionsToClose()
    {
        List<Auction> allAuctions = _auctionRepository.GetAll();
        List<Auction> result = new List<Auction>();

        foreach (Auction auction in allAuctions)
        {
            if (!auction.IsClosed && auction.EndDate <= DateTime.Now)
            {
                result.Add(auction);
            }
        }

        return result;
    }
}
