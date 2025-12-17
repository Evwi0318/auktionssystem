// Service som innehåller regler för budgivning
public class BidService
{
    // Repository som pratar med Bid-tabellen i databasen
    private readonly IBidRepository _bidRepository;

    // Konstruktorn tar emot ett IBidRepository så vi kan använda det i metoderna
    public BidService(IBidRepository bidRepository)
    {
        // Sparar repositoryt i den privata variabeln så resten av klassen kan använda det
        _bidRepository = bidRepository;
    }

   
}


