namespace UnitTests
{
    [TestFixture]
    [Category("MCDC")]
    public class McdcTests
    {
        [Test]
        public void TC_01_Normal()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([new(100m, "US", true)], 1000m, 500m);
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        [Description("D1.C1a")]
        public void TC_02_NullList()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions(null, 1000m, 500m);
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        [Description("D1.C1b")]
        public void TC_03_EmptyList()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([], 1000m, 500m);
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        [Description("D1.C1c")]
        public void TC_04_TooManyTransactions()
        {
            var transactions = Enumerable.Range(0, 101)
                .Select(_ => new Transaction(10m, "US", true))
                .ToList();
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 5000m, 2000m);
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        [Description("D1.C1d")]
        public void TC_05_NegativeBalance()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([new(100m, "US", true)], -1m, 500m);
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        [Description("D1.C1e")]
        public void TC_06_ZeroDailyLimit()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([new(100m, "US", true)], 1000m, 0m);
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        [Description("D3.C3a")]
        public void TC_07_NullTransaction()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([null!], 1000m, 500m);
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        [Description("D3.C3b")]
        public void TC_08_ZeroAmount()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([new(0m, "US", true)], 1000m, 500m);
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        [Description("D3.C3c")]
        public void TC_09_ExceedsMaxAmount()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([new(1_000_000_001m, "US", true)], 2_000_000_000m, 2_000_000_000m);
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        [Description("D3.C3d, D11.C11a")]
        public void TC_10_CountryEmpty()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([new(100m, "", true)], 1000m, 500m);
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        [Description("D11.C11b")]
        public void TC_11_CountryWrongLength()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([new(100m, "USA", true)], 1000m, 500m);
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        [Description("D12.C12a=F")]
        public void TC_12_CountryFirstCharNotLetter()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([new(100m, "1S", true)], 1000m, 500m);
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        [Description("D12.C12b=F")]
        public void TC_13_CountrySecondCharNotLetter()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([new(100m, "U1", true)], 1000m, 500m);
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        [Description("D12.C12c=T, C12d=T")]
        public void TC_14_CountryLowerValid()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([new(100m, "us", true)], 1000m, 500m);
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        [Description("D12.C12c=F")]
        public void TC_15_CountryFirstCharNotLower()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([new(100m, "1s", true)], 1000m, 500m);
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        [Description("D12.C12d=F")]
        public void TC_16_CountrySecondCharNotLower()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([new(100m, "u1", true)], 1000m, 500m);
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        [Description("D4.T, D5.F")]
        public void TC_17_UnauthorizedBoundary5000()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([new(5000m, "US", false)], 10000m, 5000m);
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        [Description("D4.T, D5.T")]
        public void TC_18_SingleHighRiskUnauthorized()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([new(5001m, "US", false)], 10000m, 10000m);
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        [Description("D6.C6a")]
        public void TC_19_ExceedsBalance()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([new(1100m, "US", true)], 1000m, 2000m);
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }

        [Test]
        [Description("D6.C6b")]
        public void TC_20_MultipleHighRisk()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions(
                [new(6000m, "US", false), new(6000m, "US", false)],
                20000m,
                20000m);
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }

        [Test]
        [Description("D6.C6c, D10.TTT")]
        public void TC_21_RapidCountryChange()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions(
                [new(100m, "US", true), new(100m, "CA", true), new(100m, "FR", true)],
                1000m,
                500m);
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }

        [Test]
        [Description("D10.C10a=F")]
        public void TC_22_CountrySame12()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions(
                [new(100m, "US", true), new(100m, "US", true), new(100m, "CA", true)],
                1000m,
                500m);
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        [Description("D10.C10b=F")]
        public void TC_23_CountrySame23()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions(
                [new(100m, "US", true), new(100m, "CA", true), new(100m, "CA", true)],
                1000m,
                500m);
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        [Description("D10.C10c=F")]
        public void TC_24_CountrySame13CaseInsensitive()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions(
                [new(100m, "US", true), new(100m, "CA", true), new(100m, "us", true)],
                1000m,
                500m);
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        [Description("D7.C7a")]
        public void TC_25_ExceedsDailyLimit()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions([new(600m, "US", true)], 1000m, 500m);
            Assert.That(result, Is.EqualTo(FraudResult.Suspicious));
        }

        [Test]
        [Description("D7.C7b")]
        public void TC_26_MultipleUnauthorized()
        {
            FraudResult result = FraudDetector.AnalyzeTransactions(
                [new(100m, "US", false), new(100m, "US", false)],
                1000m,
                500m);
            Assert.That(result, Is.EqualTo(FraudResult.Suspicious));
        }
    }
}
