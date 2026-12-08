namespace UnitTests
{
    [TestFixture]
    public class EquivalencePartitioningTests
    {
        private List<Transaction> transactions;

        [SetUp]
        public void SetUp()
        {
            transactions = new List<Transaction>() { new Transaction(100m, "RO", true) };
        }

        #region Invalid Partition Tests

        [Test]
        public void AnalyzeTransactions_WhenTransactionsListIsNull_ReturnsInvalidInput()
        {
            // Arrange
            transactions = null!;

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenTransactionsListIsEmpty_ReturnsInvalidInput()
        {
            // Arrange
            transactions = new List<Transaction>();

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenTransactionsCountExceeds100_ReturnsInvalidInput()
        {
            // Arrange
            transactions = Enumerable.Repeat(new Transaction(1m, "RO", true), 101).ToList();

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenAccountBalanceIsNegative_ReturnsInvalidInput()
        {
            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, -1, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenDailyLimitIsZero_ReturnsInvalidInput()
        {
            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 0);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenDailyLimitIsNegative_ReturnsInvalidInput()
        {
            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, -1);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenTransactionIsNull_ReturnsInvalidInput()
        {
            // Arrange
            transactions[0] = null!;

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenAmountIsZero_ReturnsInvalidInput()
        {
            // Arrange
            transactions[0] = new Transaction(0, "US", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenAmountIsNegative_ReturnsInvalidInput()
        {
            // Arrange
            transactions[0] = new Transaction(-1, "US", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenAmountExceedsMaximumAllowed_ReturnsInvalidInput()
        {
            // Arrange
            transactions[0] = new Transaction(2000000000m, "US", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenCountryCodeIsNull_ReturnsInvalidInput()
        {
            // Arrange
            transactions[0] = new Transaction(100m, null!, true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenCountryCodeIsEmpty_ReturnsInvalidInput()
        {
            // Arrange
            transactions[0] = new Transaction(100m, "", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenCountryCodeHasLength1_ReturnsInvalidInput()
        {
            // Arrange
            transactions[0] = new Transaction(100m, "I", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenCountryCodeHasLength3_ReturnsInvalidInput()
        {
            // Arrange
            transactions[0] = new Transaction(100m, "USA", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenCountryCodeHasUpperAndLowerCasing_ReturnsInvalidInput()
        {
            // Arrange
            transactions[0] = new Transaction(100m, "Us", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Test]
        public void AnalyzeTransactions_WhenCountryCodeHasDigits_ReturnsInvalidInput()
        {
            // Arrange
            transactions[0] = new Transaction(100m, "U1", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        #endregion

        #region Valid partition Tests

        [Test]
        public void AnalyzeTransactions_WhenCountryCodeIsUpper_ReturnsNormal()
        {
            // Arrange
            transactions[0] = new Transaction(100m, "RO", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        public void AnalyzeTransactions_WhenCountryCodeIsLower_ReturnsNormal()
        {
            // Arrange
            transactions[0] = new Transaction(100m, "ro", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        public void AnalyzeTransactions_WhenTotalAmountExceedsAccountBalance_ReturnsBlocked()
        {
            // Arrange
            transactions[0] = new Transaction(1500m, "RO", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 2000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }

        [Test]
        public void AnalyzeTransactions_WhenTwoTransactionsWithHighRisk_ReturnsBlocked()
        {
            // Arrange
            transactions[0] = new Transaction(6000m, "RO", false);
            transactions.Add(new Transaction(7000m, "DE", false));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 100000m, 100000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }

        [Test]
        public void AnalyzeTransactions_WhenAuthorizedTransactionsExceedHighRiskAmount_ReturnsNormal()
        {
            // Arrange
            transactions[0] = new Transaction(6000m, "RO", true);
            transactions.Add(new Transaction(7000m, "DE", true));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 100000m, 100000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        public void AnalyzeTransactions_WhenThreeTransactionsWithRapidCountryChanges_ReturnsBlocked()
        {
            // Arrange
            transactions.Add(new Transaction(200m, "DE", true));
            transactions.Add(new Transaction(300m, "FR", true));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }

        [Test]
        public void AnalyzeTransactions_WhenAmountExceedsDailyLimit_ReturnsSuspicious()
        {
            // Arrange
            transactions[0] = new Transaction(2000m, "RO", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 10000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Suspicious));
        }


        [Test]
        public void AnalyzeTransactions_WhenTwoUnauthorizedTransactions_ReturnsSuspicious()
        {
            // Arrange
            transactions[0] = new Transaction(2000m, "RO", false);
            transactions.Add(new Transaction(3000m, "DE", false));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 10000m, 10000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Suspicious));
        }

        [Test]
        public void AnalyzeTransactions_WhenOnlyOneUnauthorisedTransactionWithHighRisk_ReturnsNormal()
        {
            // Arrange
            transactions[0] = new Transaction(6000m, "RO", false);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 10000m, 10000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        public void AnalyzeTransactions_WhenCountryCodesAreCaseInsensitive_ReturnsNormal()
        {
            // Arrange
            transactions.Add(new Transaction(3000m, "ro", true));
            transactions.Add(new Transaction(4000m, "FR", true));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 10000m, 10000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        [Test]
        public void AnalyzeTransactions_WhenCountryCodesAlternate_ReturnsNormal()
        {
            // Arrange
            transactions.Add(new Transaction(3000m, "FR", true));
            transactions.Add(new Transaction(4000m, "RO", true));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 10000m, 10000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }

        #endregion

    }
}
