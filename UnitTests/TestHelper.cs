using Bogus;

namespace UnitTests
{
    public static class TestHelper
    {
        public static Faker<Transaction> TransactionFaker()
        {
            return new Faker<Transaction>()
                .UseSeed(1234)
                .CustomInstantiator(f => new Transaction(
                    f.Random.Decimal(1m, 1000m),    
                    f.PickRandom("US", "CA", "DE", "FR", "GB"),
                    f.Random.Bool()));
        }
    }
}
