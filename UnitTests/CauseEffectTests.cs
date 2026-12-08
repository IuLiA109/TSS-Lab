namespace UnitTests
{
    // Cauze:
    // C1 total > sold | C2 riscRidicat > 1 | C3 schimbareRapidaTara | C4 total > limita |
    // C5 neautorizate > 1 | C6 lista invalida | C7 sold < 0 sau limita <= 0 | C8 tranzactie invalida
    
    // Constrangere:
    // C2 => C5 (Requires)

    // Efecte:
    // E0 InvalidInput | E1 Blocked | E2 Suspicious | E3 Normal
    [TestFixture]
    public class CauseEffectTests
    {
        private List<Transaction> transactions;

        [SetUp]
        public void SetUp()
        {
            transactions = new List<Transaction>() { new Transaction(100m, "RO", true) };
        }

        [Description("C6=1 C7=0 C8=0")]
        [Test]
        public void AnalyzeTransactions_WhenTransactionsListIsNull_ReturnsInvalidInput()
        {
            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(null, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Description("C6=0 C7=1 C8=0")]
        [Test]
        public void AnalyzeTransactions_WhenNegativeBalance_ReturnsInvalidInput()
        {
            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, -1m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Description("C6=0 C7=1 C8=0")]
        [Test]
        public void AnalyzeTransactions_WhenDailyLimit0_ReturnsInvalidInput()
        {
            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 0m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Description("C6=0 C7=0 C8=1")]
        [Test]
        public void AnalyzeTransactions_WhenInvalidTransaction_ReturnsInvalidInput()
        {
            //Arrange
            transactions[0] = new Transaction(-100m, "RO", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Description("C6=0 C7=1 C8=0 C1=1")]
        [Test]
        public void AnalyzeTransactions_WhenInvalidInputAndBlockingConditionMet_ReturnsInvalidInput()
        {
            // Arrange
            transactions[0] = new Transaction(2000m, "RO", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 0m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.InvalidInput));
        }

        [Description("C1=1 C2=0 C3=0 C4=0 C5=0")]
        [Test]
        public void AnalyzeTransactions_WhenTotalAmountIsGreaterThanBalance_ReturnsBlocked()
        {
            //Arrange
            transactions[0] = new Transaction(2000m, "RO", true);

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 5000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }

        [Description("C1=0 C2=1 C3=0 C4=0 C5=1")]
        [Test]
        public void AnalyzeTransactions_WhenTwoHighRiskTransactions_ReturnsBlocked()
        {
            //Arrange
            transactions[0] = new Transaction(6000m, "RO", false);
            transactions.Add(new Transaction(6000m, "RO", false));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 100000m, 100000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }

        [Description("C1=0 C2=0 C3=1 C4=0 C5=0")]
        [Test]
        public void AnalyzeTransactions_WhenRapidCountryChange_ReturnsBlocked()
        {
            //Arrange
            transactions.Add(new Transaction(100m, "DE", true));
            transactions.Add(new Transaction(100m, "FR", true));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }
        
        [Description("C1=1 C2=0 C3=1 C4=1 C5=1")]
        [Test]
        public void AnalyzeTransactions_WhenBlockingAndSuspiciousConditionsMet_ReturnsBlocked()
        {
            //Arrange
            transactions[0] = new Transaction(3000m, "RO", false);
            transactions.Add(new Transaction(3000m, "DE", false));
            transactions.Add(new Transaction(3000m, "FR", false));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 5000m, 5000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }

        [Description("C1=1 C2=1 C3=1 C4=1 C5=1")]
        [Test]
        public void AnalyzeTransactions_WhenAllConditionsMet_ReturnsBlocked()
        {
            //Arrange
            transactions[0] = new Transaction(6000m, "RO", false);
            transactions.Add(new Transaction(6000m, "DE", false));
            transactions.Add(new Transaction(6000m, "FR", false));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 1000m, 1000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Blocked));
        }

        [Description("C1=0 C2=0 C3=0 C4=1 C5=0")]
        [Test]
        public void AnalyzeTransactions_WhenTotalAmountExceedsDailyLimit_ReturnsSuspicious()
        {
            //Arrange
            transactions[0] = new Transaction(3000m, "RO", true);
            transactions.Add(new Transaction(3000m, "RO", true));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 10000m, 5000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Suspicious));
        }

        [Description("C1=0 C2=0 C3=0 C4=0 C5=1")]
        [Test]
        public void AnalyzeTransactions_WhenTwoUnauthorizedTransactions_ReturnsSuspicious()
        {
            //Arrange
            transactions[0] = new Transaction(100m, "RO", false);
            transactions.Add(new Transaction(100m, "RO", false));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 10000m, 5000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Suspicious));
        }

        [Description("C1=0 C2=0 C3=0 C4=1 C5=1")]
        [Test]
        public void AnalyzeTransactions_WhenTotalAmountExceedsDailyLimitAndTwoUnauthorizedTransactions_ReturnsSuspicious()
        {
            //Arrange
            transactions[0] = new Transaction(3000m, "RO", false);
            transactions.Add(new Transaction(3000m, "RO", false));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 10000m, 5000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Suspicious));
        }

        [Description("C1=0 C2=0 C3=0 C4=0 C5=0")]
        [Test]
        public void AnalyzeTransactions_WhenNoConditionsMet_ReturnsNormal()
        {
            //Arrange
            transactions[0] = new Transaction(500m, "RO", true);
            transactions.Add(new Transaction(300m, "DE", false));

            // Act
            FraudResult result = FraudDetector.AnalyzeTransactions(transactions, 10000m, 5000m);

            // Assert
            Assert.That(result, Is.EqualTo(FraudResult.Normal));
        }
    }
}
