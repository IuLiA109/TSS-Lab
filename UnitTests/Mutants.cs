public static class FraudDetectorMutants
{
    // equivalent mutant (ordin 1)
    // Original: transactions.Count == 0
    // Mutant:   transactions.Count <= 0 (ROR: == replaced with <=)
    public static FraudResult AnalyzeTransactions_EquivalentMutant(
        List<Transaction>? transactions,
        decimal accountBalance,
        decimal dailyLimit)
    {
        if (transactions is null || transactions.Count <= 0 || transactions.Count > 100 || accountBalance < 0 || dailyLimit <= 0)
        {
            return FraudResult.InvalidInput;
        }

        decimal totalAmount = 0;
        int unauthorizedCount = 0;
        int highRiskCount = 0;

        foreach (Transaction? transaction in transactions)
        {
            if (transaction is null || transaction.Amount <= 0 || transaction.Amount > 1_000_000_000m ||
                !IsValidCountryCode(transaction.CountryCode))
            {
                return FraudResult.InvalidInput;
            }

            totalAmount += transaction.Amount;

            if (!transaction.IsAuthorized)
            {
                unauthorizedCount++;

                if (transaction.Amount > 5000m)
                {
                    highRiskCount++;
                }
            }
        }

        bool rapidCountryChange = HasRapidCountryChange(transactions);
        bool exceedsBalance = totalAmount > accountBalance;
        bool multipleHighRisk = highRiskCount > 1;
        bool exceedsDailyLimit = totalAmount > dailyLimit;
        bool multipleUnauthorized = unauthorizedCount > 1;

        if (exceedsBalance || multipleHighRisk || rapidCountryChange)
        {
            return FraudResult.Blocked;
        }

        if (exceedsDailyLimit || multipleUnauthorized)
        {
            return FraudResult.Suspicious;
        }

        return FraudResult.Normal;
    }

    // Mutant 1 (killed)
    // Original: bool exceedsDailyLimit = totalAmount > dailyLimit;
    // Mutant:   bool exceedsDailyLimit = totalAmount < dailyLimit;
    public static FraudResult AnalyzeTransactions_MutantKilled(
        List<Transaction>? transactions,
        decimal accountBalance,
        decimal dailyLimit)
    {
        if (transactions is null || transactions.Count == 0 || transactions.Count > 100 || accountBalance < 0 || dailyLimit <= 0)
        {
            return FraudResult.InvalidInput;
        }

        decimal totalAmount = 0;
        int unauthorizedCount = 0;
        int highRiskCount = 0;

        foreach (Transaction? transaction in transactions)
        {
            if (transaction is null || transaction.Amount <= 0 || transaction.Amount > 1_000_000_000m ||
                !IsValidCountryCode(transaction.CountryCode))
            {
                return FraudResult.InvalidInput;
            }

            totalAmount += transaction.Amount;

            if (!transaction.IsAuthorized)
            {
                unauthorizedCount++;

                if (transaction.Amount > 5000m)
                {
                    highRiskCount++;
                }
            }
        }

        bool rapidCountryChange = HasRapidCountryChange(transactions);
        bool exceedsBalance = totalAmount > accountBalance;
        bool multipleHighRisk = highRiskCount > 1;
        bool exceedsDailyLimit = totalAmount < dailyLimit; // > replaced with <
        bool multipleUnauthorized = unauthorizedCount > 1;

        if (exceedsBalance || multipleHighRisk || rapidCountryChange)
        {
            return FraudResult.Blocked;
        }

        if (exceedsDailyLimit || multipleUnauthorized)
        {
            return FraudResult.Suspicious;
        }

        return FraudResult.Normal;
    }

    
    // Mutant 2 (survived)
    // Original: if (transaction.Amount > 5000m)
    // Mutant:   if (transaction.Amount >= 5000m)
    public static FraudResult AnalyzeTransactions_MutantSurvived(
        List<Transaction>? transactions,
        decimal accountBalance,
        decimal dailyLimit)
    {
        if (transactions is null || transactions.Count == 0 || transactions.Count > 100 || accountBalance < 0 || dailyLimit <= 0)
        {
            return FraudResult.InvalidInput;
        }

        decimal totalAmount = 0;
        int unauthorizedCount = 0;
        int highRiskCount = 0;

        foreach (Transaction? transaction in transactions)
        {
            if (transaction is null || transaction.Amount <= 0 || transaction.Amount > 1_000_000_000m ||
                !IsValidCountryCode(transaction.CountryCode))
            {
                return FraudResult.InvalidInput;
            }

            totalAmount += transaction.Amount;

            if (!transaction.IsAuthorized)
            {
                unauthorizedCount++;

                if (transaction.Amount >= 5000m) // > replaced with >=
                {
                    highRiskCount++;
                }
            }
        }

        bool rapidCountryChange = HasRapidCountryChange(transactions);
        bool exceedsBalance = totalAmount > accountBalance;
        bool multipleHighRisk = highRiskCount > 1;
        bool exceedsDailyLimit = totalAmount > dailyLimit;
        bool multipleUnauthorized = unauthorizedCount > 1;

        if (exceedsBalance || multipleHighRisk || rapidCountryChange)
        {
            return FraudResult.Blocked;
        }

        if (exceedsDailyLimit || multipleUnauthorized)
        {
            return FraudResult.Suspicious;
        }

        return FraudResult.Normal;
    }

    private static bool HasRapidCountryChange(List<Transaction> transactions)
    {
        if (transactions.Count < 3)
        {
            return false;
        }

        var index = 0;
        while (index <= transactions.Count - 3)
        {
            string country1 = transactions[index].CountryCode;
            string country2 = transactions[index + 1].CountryCode;
            string country3 = transactions[index + 2].CountryCode;

            if (!string.Equals(country1, country2, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(country2, country3, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(country1, country3, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            index++;
        }

        return false;
    }

    private static bool IsValidCountryCode(string countryCode)
    {
        if (string.IsNullOrEmpty(countryCode) || countryCode.Length != 2)
        {
            return false;
        }

        return (char.IsAsciiLetterUpper(countryCode[0]) && char.IsAsciiLetterUpper(countryCode[1])) ||
               (char.IsAsciiLetterLower(countryCode[0]) && char.IsAsciiLetterLower(countryCode[1]));
    }
}
