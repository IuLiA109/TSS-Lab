namespace UnitTests
{
    [TestFixture]
    [Category("ManualMutants")]
    public class ManualMutantTests
    {
        [Test]
        public void MutantKilled_OnTC01Normal_ReturnsDifferentResultFromOriginal()
        {
            var transactions = new List<Transaction> { new(100m, "US", true) };

            FraudResult original = FraudDetector.AnalyzeTransactions(transactions, 1000m, 500m);
            FraudResult mutant = FraudDetectorMutants.AnalyzeTransactions_MutantKilled(transactions, 1000m, 500m);

            Assert.That(original, Is.EqualTo(FraudResult.Normal));
            Assert.That(mutant, Is.EqualTo(FraudResult.Suspicious));
            Assert.That(mutant, Is.Not.EqualTo(original));
        }

        [Test]
        public void MutantSurvived_OnTC01Normal_ReturnsSameResultAsOriginal()
        {
            var transactions = new List<Transaction> { new(100m, "US", true) };

            FraudResult original = FraudDetector.AnalyzeTransactions(transactions, 1000m, 500m);
            FraudResult mutant = FraudDetectorMutants.AnalyzeTransactions_MutantSurvived(transactions, 1000m, 500m);

            Assert.That(original, Is.EqualTo(FraudResult.Normal));
            Assert.That(mutant, Is.EqualTo(original));
        }
    }
}
