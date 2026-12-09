# Proiect TSS (Detector Fraude)

## Rulare proiect

```bash
dotnet run
```

## Rulare teste (NUnit)

- Toate testele:
  ```bash
  dotnet test UnitTests/UnitTests.csproj
  ```
- Cerinta 1 (EP, BVA, CEG):
  ```bash
  dotnet test UnitTests/UnitTests.csproj --filter "FullyQualifiedName~EquivalencePartitioningTests"
  dotnet test UnitTests/UnitTests.csproj --filter "FullyQualifiedName~BoundaryValueTests"
  dotnet test UnitTests/UnitTests.csproj --filter "FullyQualifiedName~CauseEffectTests"
  ```
- Cerinta 4 (MC/DC):
  ```bash
  dotnet test UnitTests/UnitTests.csproj --filter "TestCategory=MCDC"
  ```
- Cerintele 5, 6 (mutanti manuali):
  ```bash
  dotnet test UnitTests/UnitTests.csproj --filter "TestCategory=ManualMutants"
  ```

  `--logger "console;verbosity=detailed"`

---

## Descriere program
Programul analizeaza o lista de tranzactii impreuna cu soldul contului si limita zilnica, returnand un rezultat, dupa caz:

- **`InvalidInput`**
  - lista de tranzactii este `null`, goala sau are peste 100 de elemente
  - soldul contului este negativ (`< 0`) sau limita zilnica este `<= 0`
  - o tranzactie este `null`, are suma `<= 0` sau `> 1.000.000.000`
  - codul de tara nu are exact 2 litere (ex: rO, Ro)
- **`Blocked`**
  - suma totala a tranzactiilor depaseste soldul contului
  - exista cel putin 2 tranzactii neautorizate cu suma `> 5000`
  - apar 3 tranzactii consecutive in 3 tari diferite
- **`Suspicious`**
  - suma totala depaseste limita zilnica
  - exista cel putin 2 tranzactii neautorizate
- **`Normal`**
  - toate celelalte cazuri valide.

---

## 1. Generarea datelor de test (NUnit)

| Tehnica | Nr. teste | Ce acopera |
| :--- | :---: | :--- |
| **Equivalence Partitioning (EP)** | 27 | 16 partitii invalide si 11 partitii valide |
| **Boundary Value Analysis (BVA)** | 34 | Valori limita pentru dimensiune lista, sold, limita zilnica, sume, cod tara, prag `5000`, neautorizate si schimbari de tara |
| **Cause-Effect Graphing (CEG)** | 14 | 8 cauze (`C1..C8`), constrangerea `C2 => C5` si cele 4 efecte |

---

## 2. Acoperirea codului (Code Coverage)
Fiecare set de la punctul 1 a fost rulat separat cu `coverlet.collector` si ReportGenerator:

| Set de teste | Line coverage | Branch coverage | Method coverage |
| :--- | :---: | :---: | :---: |
| **EP** | 100% (62/62) | 100% (48/48) | 100% (3/3) |
| **BVA** | 100% (62/62) | 97.9% (47/48) | 100% (3/3) |
| **CEG** | 91.9% (57/62) | 79.1% (38/48) | 100% (3/3) |

**Comparatie:**
- **EP** obtine 100% pe linii si ramuri, deoarece testeaza explicit toate partitiile invalide ale codului de tara (`null`, gol, lungime gresita, cifre, litere mixte).
- **BVA** acopera 100% din linii, dar rateaza o ramura (47/48), fiind axat pe limite numerice si margini ASCII, nu pe cazuri precum `null`.
- **CEG** are acoperirea cea mai mica (91.9% linii, 79.1% ramuri), deoarece grupeaza validarea tranzactiei intr-o singura cauza (`C8`), fara a testa toate sub-conditiile de validare.

---

## 3. Graful orientat si complexitatea ciclomatica
- **Noduri:** 17 (`N1 -> N17`)
- **Arce:** 23 originale + 1 arc virtual (`N17 -> N1`) = 24
- **Noduri de decizie binare:** 7
- **Complexitate ciclomatica:** `V(G) = 24 - 17 + 1 = 8`

![graf](ex3-graf.png)

### Circuite liniar independente
- **C1:** `N1 -> N2 -> N3 -> N17 -> N1` (InvalidInput la D1)
- **C2:** `N1 -> N2 -> N4 -> N5 -> N6 -> N7 -> N17 -> N1` (InvalidInput la D3)
- **C3:** `N5 -> N6 -> N8 -> N5` (tranzactie autorizata, D4 fals)
- **C4:** `N5 -> N6 -> N8 -> N9 -> N5` (tranzactie neautorizata, suma `<= 5000`, D5 fals)
- **C5:** `N5 -> N6 -> N8 -> N9 -> N10 -> N5` (tranzactie neautorizata cu risc ridicat, D5 adevarat)
- **C6:** `N1 -> N2 -> N4 -> N5 -> N11 -> N12 -> N14 -> N16 -> N17 -> N1` (rezultat `Normal`)
- **C7:** `N1 -> N2 -> N4 -> N5 -> N11 -> N12 -> N14 -> N15 -> N17 -> N1` (rezultat `Suspicious`)
- **C8:** `N1 -> N2 -> N4 -> N5 -> N11 -> N12 -> N13 -> N15 -> N17 -> N1` (rezultat `Blocked`)

---

## 4. Acoperirea MC/DC
- **Criteriu:** fiecare decizie ia valorile `True`, `False`, iar fiecare conditie atomica are o pereche de teste `(False, True)` in care doar ea isi schimba valoarea si inverseaza rezultatul deciziei.

| Decizie | Conditie atomica | Test `False` | Test `True` |
| :--- | :--- | :---: | :---: |
| **D1** (`C1a \|\| C1b \|\| C1c \|\| C1d \|\| C1e`) | `C1a`: `transactions is null` | `TC_01` | `TC_02` |
| | `C1b`: `Count == 0` | `TC_01` | `TC_03` |
| | `C1c`: `Count > 100` | `TC_01` | `TC_04` |
| | `C1d`: `accountBalance < 0` | `TC_01` | `TC_05` |
| | `C1e`: `dailyLimit <= 0` | `TC_01` | `TC_06` |
| **D2** (`foreach`) | Exista element urmator | `TC_01` *(iesire)* | `TC_01` *(intrare)* |
| **D3** (`C3a \|\| C3b \|\| C3c \|\| C3d`) | `C3a`: `transaction is null` | `TC_01` | `TC_07` |
| | `C3b`: `Amount <= 0` | `TC_01` | `TC_08` |
| | `C3c`: `Amount > 1_000_000_000` | `TC_01` | `TC_09` |
| | `C3d`: `!IsValidCountryCode` | `TC_01` | `TC_10` |
| **D4** (`!IsAuthorized`) | `C4a`: `!IsAuthorized` | `TC_01` | `TC_17` |
| **D5** (`Amount > 5000m`) | `C5a`: `Amount > 5000m` | `TC_17` | `TC_18` |
| **D6** (`C6a \|\| C6b \|\| C6c`) | `C6a`: `exceedsBalance` | `TC_01` | `TC_19` |
| | `C6b`: `multipleHighRisk` | `TC_01` | `TC_20` |
| | `C6c`: `rapidCountryChange` | `TC_01` | `TC_21` |
| **D7** (`C7a \|\| C7b`) | `C7a`: `exceedsDailyLimit` | `TC_01` | `TC_25` |
| | `C7b`: `multipleUnauthorized` | `TC_01` | `TC_26` |
| **D8** (`Count < 3`) | `C8a`: `Count < 3` | `TC_21` | `TC_01` |
| **D9** (`while`) | `index <= Count - 3` | `TC_21` *(iesire)* | `TC_21` *(intrare)* |
| **D10** (`(c1 != c2) && (c2 != c3) && (c1 != c3)`) | `C10a`: `(c1 != c2)` | `TC_22` | `TC_21` |
| | `C10b`: `(c2 != c3)` | `TC_23` | `TC_21` |
| | `C10c`: `(c1 != c3)` | `TC_24` | `TC_21` |
| **D11** (`IsNullOrEmpty \|\| Length != 2`) | `C11a`: `IsNullOrEmpty` | `TC_01` | `TC_10` |
| | `C11b`: `Length != 2` | `TC_01` | `TC_11` |
| **D12** (`(U0 && U1) \|\| (L0 && L1)`) | `U0`: `char.IsAsciiLetterUpper(c[0])` | `TC_12` (`"1S"`) | `TC_01` (`"US"`) |
| | `U1`: `char.IsAsciiLetterUpper(c[1])` | `TC_13` (`"U1"`) | `TC_01` (`"US"`) |
| | `L0`: `char.IsAsciiLetterLower(c[0])` | `TC_15` (`"1s"`) | `TC_14` (`"us"`) |
| | `L1`: `char.IsAsciiLetterLower(c[1])` | `TC_16` (`"u1"`) | `TC_14` (`"us"`) |

---

## 5. Mutant de ordinul 1 echivalent
- `transactions.Count == 0` este inlocuit cu `transactions.Count <= 0` in conditia de validare initiala
- Ordinul 1 - o singura modificare sintactica atomica fata de programul original
- proprietatea `Count` a unei liste este intotdeauna `>= 0`, deci `transactions.Count <= 0` este echivalenta cu `transactions.Count == 0` pentru orice input posibil. Niciun test nu poate produce un rezultat diferit fata de programul original.

---

## 6. Mutanti ne-echivalenti pe un caz de testare
Verificat pe cazul **`TC_01_Normal`** (1 tranzactie autorizata cu suma `100`, tara `"US"`, sold `1000`, limita `500` -> rezultat original: `Normal`):

- **Mutant omorat (ROR):** `totalAmount > dailyLimit` inlocuit cu `totalAmount < dailyLimit` -> `Suspicious`
- **Mutant supravietuitor (ROR):** `transaction.Amount > 5000m` inlocuit cu `transaction.Amount >= 5000m` -> `Normal`

---

## 7. Mutation testing cu doua unelte



---

## Utilizarea instrumentelor AI

## Contributia membrilor echipei (total 100%)
