public static class McdcTests
{
    public static int RunAll()
    {
        var cases = new (string Name, Func<(FraudResult Actual, FraudResult Expected)> Run)[]
        {
            ("TC_01_Normal", () => (
                FraudDetector.AnalyzeTransactions([new(100m, "US", true)], 1000m, 500m),
                FraudResult.Normal)),
            ("TC_02_NullList (D1.C1a)", () => (
                FraudDetector.AnalyzeTransactions(null, 1000m, 500m),
                FraudResult.InvalidInput)),
            ("TC_03_EmptyList (D1.C1b)", () => (
                FraudDetector.AnalyzeTransactions([], 1000m, 500m),
                FraudResult.InvalidInput)),
            ("TC_04_TooManyTransactions (D1.C1c)", () => (
                FraudDetector.AnalyzeTransactions(
                    Enumerable.Range(0, 101).Select(_ => new Transaction(10m, "US", true)).ToList(),
                    5000m, 2000m),
                FraudResult.InvalidInput)),
            ("TC_05_NegativeBalance (D1.C1d)", () => (
                FraudDetector.AnalyzeTransactions([new(100m, "US", true)], -1m, 500m),
                FraudResult.InvalidInput)),
            ("TC_06_0-DailyLimit (D1.C1e)", () => (
                FraudDetector.AnalyzeTransactions([new(100m, "US", true)], 1000m, 0m),
                FraudResult.InvalidInput)),
            ("TC_07_NullTransaction (D3.C3a)", () => (
                FraudDetector.AnalyzeTransactions([null!], 1000m, 500m),
                FraudResult.InvalidInput)),
            ("TC_08_0-Amount (D3.C3b)", () => (
                FraudDetector.AnalyzeTransactions([new(0m, "US", true)], 1000m, 500m),
                FraudResult.InvalidInput)),
            ("TC_09_ExceedsMaxAmount (D3.C3c)", () => (
                FraudDetector.AnalyzeTransactions([new(1_000_000_001m, "US", true)], 2_000_000_000m, 2_000_000_000m),
                FraudResult.InvalidInput)),
            ("TC_10_CountryEmpty (D3.C3d, D11.C11a)", () => (
                FraudDetector.AnalyzeTransactions([new(100m, "", true)], 1000m, 500m),
                FraudResult.InvalidInput)),
            ("TC_11_CountryWrongLength (D11.C11b)", () => (
                FraudDetector.AnalyzeTransactions([new(100m, "USA", true)], 1000m, 500m),
                FraudResult.InvalidInput)),
            ("TC_12_CountryFirstCharNotLetter (D12.C12a=F)", () => (
                FraudDetector.AnalyzeTransactions([new(100m, "1S", true)], 1000m, 500m),
                FraudResult.InvalidInput)),
            ("TC_13_CountrySecondCharNotLetter (D12.C12b=F)", () => (
                FraudDetector.AnalyzeTransactions([new(100m, "U1", true)], 1000m, 500m),
                FraudResult.InvalidInput)),
            ("TC_14_CountryLowerValid (D12.C12c=T,C12d=T)", () => (
                FraudDetector.AnalyzeTransactions([new(100m, "us", true)], 1000m, 500m),
                FraudResult.Normal)),
            ("TC_15_CountryFirstCharNotLower (D12.C12c=F)", () => (
                FraudDetector.AnalyzeTransactions([new(100m, "1s", true)], 1000m, 500m),
                FraudResult.InvalidInput)),
            ("TC_16_CountrySecondCharNotLower (D12.C12d=F)", () => (
                FraudDetector.AnalyzeTransactions([new(100m, "u1", true)], 1000m, 500m),
                FraudResult.InvalidInput)),
            ("TC_17_UnauthorizedBoundary5000 (D4.T, D5.F)", () => (
                FraudDetector.AnalyzeTransactions([new(5000m, "US", false)], 10000m, 5000m),
                FraudResult.Normal)),
            ("TC_18_SingleHighRiskUnauthorized (D4.T, D5.T)", () => (
                FraudDetector.AnalyzeTransactions([new(5001m, "US", false)], 10000m, 10000m),
                FraudResult.Normal)),
            ("TC_19_ExceedsBalance (D6.C6a)", () => (
                FraudDetector.AnalyzeTransactions([new(1100m, "US", true)], 1000m, 2000m),
                FraudResult.Blocked)),
            ("TC_20_MultipleHighRisk (D6.C6b)", () => (
                FraudDetector.AnalyzeTransactions([new(6000m, "US", false), new(6000m, "US", false)], 20000m, 20000m),
                FraudResult.Blocked)),
            ("TC_21_RapidCountryChange (D6.C6c, D10.TTT)", () => (
                FraudDetector.AnalyzeTransactions(
                    [new(100m, "US", true), new(100m, "CA", true), new(100m, "FR", true)],
                    1000m, 500m),
                FraudResult.Blocked)),
            ("TC_22_CountrySame12 (D10.C10a=F)", () => (
                FraudDetector.AnalyzeTransactions(
                    [new(100m, "US", true), new(100m, "US", true), new(100m, "CA", true)],
                    1000m, 500m),
                FraudResult.Normal)),
            ("TC_23_CountrySame23 (D10.C10b=F)", () => (
                FraudDetector.AnalyzeTransactions(
                    [new(100m, "US", true), new(100m, "CA", true), new(100m, "CA", true)],
                    1000m, 500m),
                FraudResult.Normal)),
            ("TC_24_CountrySame13CaseInsensitive (D10.C10c=F)", () => (
                FraudDetector.AnalyzeTransactions(
                    [new(100m, "US", true), new(100m, "CA", true), new(100m, "us", true)],
                    1000m, 500m),
                FraudResult.Normal)),
            ("TC_25_ExceedsDailyLimit (D7.C7a)", () => (
                FraudDetector.AnalyzeTransactions([new(600m, "US", true)], 1000m, 500m),
                FraudResult.Suspicious)),
            ("TC_26_MultipleUnauthorized (D7.C7b)", () => (
                FraudDetector.AnalyzeTransactions([new(100m, "US", false), new(100m, "US", false)], 1000m, 500m),
                FraudResult.Suspicious)),
        };

        int failures = 0;
        foreach (var (name, run) in cases)
        {
            var (actual, expected) = run();
            bool testPassed = (actual == expected);
            if (!testPassed) failures++;
            Console.WriteLine($"[{(testPassed ? "PASS" : "FAIL")}] {name}: expected={expected}, actual={actual}");
        }

        Console.WriteLine($"MC/DC: {cases.Length - failures}/{cases.Length} passed\n\n");

        var tc01Transactions = new List<Transaction> { new(100m, "US", true) };
        FraudResult originalResult = FraudDetector.AnalyzeTransactions(tc01Transactions, 1000m, 500m);
        FraudResult mutant1Result = FraudDetectorMutants.AnalyzeTransactions_MutantKilled(tc01Transactions, 1000m, 500m);
        FraudResult mutant2Result = FraudDetectorMutants.AnalyzeTransactions_MutantSurvived(tc01Transactions, 1000m, 500m);

        bool mutant1Killed = (mutant1Result != originalResult);
        bool mutant2Survived = (mutant2Result == originalResult);
        Console.WriteLine($"Original(TC_01_Normal)       = {originalResult}");
        Console.WriteLine($"Mutant 1 (Killed)            = {mutant1Result} -> {(mutant1Killed ? "killed" : "survived")}");
        Console.WriteLine($"Mutant 2 (Survived)          = {mutant2Result} -> {(mutant2Survived ? "survived" : "killed")}");

        if (!mutant1Killed || !mutant2Survived)
        {
            failures++;
        }

        return failures == 0 ? 0 : 1;
    }
}
