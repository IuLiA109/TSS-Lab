using NUnit.Framework;

namespace UnitTests
{
    [TestFixture]
    public class BoundaryValueTests
    {
        private List<Transaction> transactions;

        [SetUp]
        public void SetUp()
        {
            transactions = new List<Transaction>() { new Transaction(100m, "RO", true) };
        }

        #region Transactions Count Boundary Tests

        [Test]
        public void AnalyzeTransactions_WhenTransactionsCountIs0_ReturnsInvalidInput()
        {
            // Arrange
            transactions = new List<Transaction>();

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenTransactionsCountIs1_ReturnsNormal()
        {
            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        public void AnalyzeTransactions_WhenTransactionsCountIs2_ReturnsNormal()
        {
            // Arrange
            transactions.Add(new Transaction(200m, "RO", true));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        public void AnalyzeTransactions_WhenTransactionsCountIs99_ReturnsNormal()
        {
            // Arrange
            transactions = Enumerable.Repeat(new Transaction(1m, "RO", true), 99).ToList();

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        public void AnalyzeTransactions_WhenTransactionsCountIs100_ReturnsNormal()
        {
            // Arrange
            transactions = Enumerable.Repeat(new Transaction(1m, "RO", true), 100).ToList();

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        public void AnalyzeTransactions_WhenTransactionsCountIs101_ReturnsInvalidInput()
        {
            // Arrange
            transactions = Enumerable.Repeat(new Transaction(1m, "RO", true), 101).ToList();

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        #endregion

        #region Account Balance Boundary Tests

        [Test]
        public void AnalyzeTransactions_WhenAccountBalanceIsMinus001_ReturnsInvalidInput()
        {
            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, -0.01m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenAccountBalanceIs0_ReturnsBlocked()
        {
            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 0m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }

        [Test]
        public void AnalyzeTransactions_WhenAccountBalanceIs001_ReturnsNormal()
        {
            //Arrange
            transactions[0] = new Transaction(0.01m, "RO", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 0.01m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        #endregion

        #region Daily Limit Boundary Tests

        [Test]
        public void AnalyzeTransactions_WhenDailyLimitIsMinus001_ReturnsInvalidInput()
        {
            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, -0.01m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenDailyLimitIs0_ReturnsInvalidInput()
        {
            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 0m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenDailyLimitIs001_ReturnsNormal()
        {
            //Arrange
            transactions[0] = new Transaction(0.01m, "RO", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 0.01m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        #endregion

        #region Transaction Amount Boundary Tests

        [Test]
        public void AnalyzeTransactions_WhenTransactionAmountIsMinus001_ReturnsInvalidInput()
        {
            //Arrange
            transactions[0] = new Transaction(-0.01m, "RO", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenTransactionAmountIs0_ReturnsInvalidInput()
        {
            //Arrange
            transactions[0] = new Transaction(0m, "RO", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenTransactionAmountIs001_ReturnsNormal()
        {
            //Arrange
            transactions[0] = new Transaction(0.01m, "RO", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 100m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        public void AnalyzeTransactions_WhenTransactionAmountIsMaximum_ReturnsNormal()
        {
            //Arrange
            transactions[0] = new Transaction(1_000_000_000m, "RO", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1_000_000_000m, 1_000_000_000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        public void AnalyzeTransactions_WhenTransactionAmountIsMaximum001_ReturnsInvalidInput()
        {
            //Arrange
            transactions[0] = new Transaction(1_000_000_000.01m, "RO", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 5_000_000_000m, 5_000_000_000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        #endregion

        #region Country Code Boundary Tests

        [Test]
        public void AnalyzeTransactions_WhenCountryCodeLengthIs1_ReturnsInvalidInput()
        {
            // Arrange
            transactions[0] = new Transaction(100m, "R", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenCountryCodeLengthIs2_ReturnsNormal()
        {
            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        public void AnalyzeTransactions_WhenCountryCodeLengthIs3_ReturnsInvalidInput()
        {
            // Arrange
            transactions[0] = new Transaction(100m, "ROR", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [TestCase("@@")]
        [TestCase("[[")]
        [TestCase("``")]
        [TestCase("{{")]
        public void AnalyzeTransactions_WhenCountryCodeCharIsOutsideLetterRange_ReturnsInvalidInput(string code)
        {
            // Arrange
            transactions[0] = new Transaction(100m, code, true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [TestCase("AA")]
        [TestCase("ZZ")]
        [TestCase("aa")]
        [TestCase("zz")]
        public void AnalyzeTransactions_WhenCountryCodeCharIsAtLetterRangeEdge_ReturnsNormal(string code)
        {
            // Arrange
            transactions[0] = new Transaction(100m, code, true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        #endregion

        #region Total Amount vs Account Balance Boundary Tests

        [Test]
        public void AnalyzeTransactions_WhenTotalAmountIsEqualToBalance_ReturnsNormal()
        {
            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 100m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        public void AnalyzeTransactions_WhenTotalAmountIsBalancePlus001_ReturnsBlocked()
        {
            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 99.99m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }

        #endregion

        #region Total Amount vs Daily Limit Boundary Tests

        [Test]
        public void AnalyzeTransactions_WhenTotalAmountIsEqualToDailyLimit_ReturnsNormal()
        {
            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 100m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        public void AnalyzeTransactions_WhenTotalAmountIsDailyLimitPlus001_ReturnsSuspicious()
        {
            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 99.99m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Suspicious));
        }

        #endregion

        #region High Risk Boundary Tests

        [Test]
        public void AnalyzeTransactions_WhenTwoUnauthorizedTransactionsWithAmount5000_ReturnsSuspicious()
        {
            // Arrange
            transactions[0] = new Transaction(5000m, "RO", false);
            transactions.Add(new Transaction(5000m, "DE", false));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 100000m, 100000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Suspicious));
        }

        [Test]
        public void AnalyzeTransactions_WhenTwoUnauthorizedTransactionsWithAmount5000Point001_ReturnsBlocked()
        {
            // Arrange
            transactions[0] = new Transaction(5000.01m, "RO", false);
            transactions.Add(new Transaction(5000.01m, "DE", false));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 100000m, 100000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }

        [Test]
        public void AnalyzeTransactions_WhenTwoUnauthorizedTransactionsWithAmount5000Point001And5000_ReturnsSuspicious()
        {
            // Arrange
            transactions[0] = new Transaction(5000.001m, "RO", false);
            transactions.Add(new Transaction(5000m, "DE", false));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 100000m, 100000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Suspicious));
        }

        #endregion

        #region Unauthorized Count Boundary Tests

        [Test]
        public void AnalyzeTransactions_WhenOneUnauthorizedTransaction_ReturnsNormal()
        {
            // Arrange
            transactions[0] = new Transaction(100m, "RO", false);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        public void AnalyzeTransactions_WhenTwoUnauthorizedTransactions_ReturnsSuspicious()
        {
            // Arrange
            transactions[0] = new Transaction(100m, "RO", false);
            transactions.Add(new Transaction(100m, "DE", false));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Suspicious));
        }

        #endregion

        #region Rapid Country Change Boundary Tests

        [Test]
        public void AnalyzeTransactions_WhenTwoTransactionsFromDifferentCountries_ReturnsNormal()
        {
            // Arrange
            transactions.Add(new Transaction(100m, "DE", true));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        public void AnalyzeTransactions_WhenThreeTransactionsFromThreeDifferentCountries_ReturnsBlocked()
        {
            // Arrange
            transactions.Add(new Transaction(100m, "DE", true));
            transactions.Add(new Transaction(100m, "FR", true));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }

        [Test]
        public void AnalyzeTransactions_WhenThreeCountryChangesAtBeginning_ReturnsBlocked()
        {
            // Arrange
            transactions.Add(new Transaction(100m, "DE", true));
            transactions.Add(new Transaction(100m, "FR", true));
            transactions.Add(new Transaction(100m, "FR", true));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }

        [Test]
        public void AnalyzeTransactions_WhenThreeCountryChangesAtEnd_ReturnsBlocked()
        {
            // Arrange
            transactions.Add(new Transaction(100m, "RO", true));
            transactions.Add(new Transaction(100m, "DE", true));
            transactions.Add(new Transaction(100m, "FR", true));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }

        [Test]
        public void AnalyzeTransactions_WhenFourTransactionsWithoutThreeDistinctCountriesInARow_ReturnsNormal()
        {
            // Arrange
            transactions.Add(new Transaction(100m, "DE", true));
            transactions.Add(new Transaction(100m, "DE", true));
            transactions.Add(new Transaction(100m, "RO", true));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        #endregion
    }
}
