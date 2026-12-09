![graf](ex3-graf.png)

## Running the project

- Run default demo:
  ```bash
  dotnet run
  ```

## Running the tests (NUnit)

- Run all tests:
  ```bash
  dotnet test UnitTests/UnitTests.csproj
  ```
- Run ex1 tests (Equivalence Partitioning, Boundary Value Analysis, Cause-Effect Graphing):
  ```bash
  dotnet test UnitTests/UnitTests.csproj --filter "TestCategory!=MCDC&TestCategory!=ManualMutants"
  ```
- Run ex4 tests (MC/DC):
  ```bash
  dotnet test UnitTests/UnitTests.csproj --filter "TestCategory=MCDC"
  ```
- Run ex6 tests (manual mutants check):
  ```bash
  dotnet test UnitTests/UnitTests.csproj --filter "TestCategory=ManualMutants"
  ```