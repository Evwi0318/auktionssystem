using Xunit;
using System.Collections.Generic;

namespace Test.AuctionTests
{
    public class AuctionServiceTest
    {
        [Fact]
        public void CreateAuction_CreatesAuction()
        {
            FakeAuctionRepository repo = new FakeAuctionRepository();
            AuctionService service = new AuctionService(repo);

            service.CreateAuction(1, "Test", "Test desc", 100);

            var auctions = repo.GetAll();

            Assert.Single(auctions);
            Assert.Equal(1, auctions[0].UserId);
        }
    }

    public class FakeAuctionRepository : IAuctionRepository
    {
        private readonly List<Auction> _auctions = new();
        private int _id = 1;

        public void Add(Auction auction)
        {
            auction.Id = _id++;
            _auctions.Add(auction);
        }

        public Auction? GetById(int id)
        {
            foreach (var auction in _auctions)
                if (auction.Id == id)
                    return auction;

            return null;
        }

        public List<Auction> GetAll()
        {
            return _auctions;
        }

        public List<Auction> GetActiveAuctions()
        {
            List<Auction> result = new();
            foreach (var auction in _auctions)
                if (!auction.IsClosed)
                    result.Add(auction);

            return result;
        }

        public List<Auction> GetByUserId(int userId)
        {
            List<Auction> result = new();
            foreach (var auction in _auctions)
                if (auction.UserId == userId)
                    result.Add(auction);

            return result;
        }

        public void Update(Auction auction)
        {
            for (int i = 0; i < _auctions.Count; i++)
                if (_auctions[i].Id == auction.Id)
                    _auctions[i] = auction;
        }
    }
}
