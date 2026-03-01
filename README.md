# YahtzeeGame

Functional Yahtzee simulation implemented in C# using immutable state and declarative programming patterns.

## How to Run
1. Clone the repository
2. Open in Rider or Visual Studio
3. Build and run the project
4. View the simulation output in the console

---

## Kursmålsuppfyllelse

### Kunskaper

| Mål | Beskrivning | Var i koden |
|-----|-------------|-------------|
| 1 | Funktionella programmeringsparadigmet | Hela projektet – rena funktioner, immutabilitet, `record`-typer |
| 2 | Rekursion | `GameEngine.Run()` anropar sig självt (rekursiv spelloop), `ScoreTree.SumScores()` och `ScoreTree.MapLeaves()` traverserar trädet rekursivt |
| 3 | Högre ordningens funktioner, delegater, `Func<>`, `Action<>`, lambda | `PipeExtension.Pipe<T,TResult>` tar `Func<T,TResult>`, `GameEngine.Logger` är `Action<string>`, lambda-uttryck genomgående i LINQ |
| 4 | Algebraiska datatyper, tuples, records | `Die`, `DiceRoll`, `Player`, `GameState`, `ScoreResult`, `ScoreCard` är records. `ResolveTurn` returnerar en tuple `(Player, DiceRoll, ScoreResult)`. `ScoreNode`/`Leaf`/`Branch` är algebraiska datatyper (sum types) |
| 5 | Datastrukturer: listor, tupler, träd | `ImmutableList`, `ImmutableDictionary`, tuple-returvärden, `ScoreTree` med `Branch`/`Leaf`-records |
| 6 | Moderna typsystem, typinferens, patterns, `var`, `=>` | `var` genomgående, `=>` expression-body syntax, pattern matching med `switch` i `ScoreTree.SumScores` |
| 7 | Lat vs ivrig evaluering | `Lazy<T>` i `GameEngine._header`, `yield return` i `TurnEngine.PlayTurnSteps()`, `IEnumerable<ScoreResult>` utvärderas lat |
| 8 | Frihet från sidoeffekter, I/O-separation | `ResolveTurn()` är helt ren (ingen I/O). `PlayTurn()` är det enda I/O-lagret. `Logger` injiceras som `Action<>` |
| 9 | Imperativ vs deklarativ programmering | `Program.cs` visar explicit imperativ `foreach`-loop vs deklarativ LINQ för samma beräkning. LINQ genomgående i `ScoringEngine`, `ScoreSelector`, `ScoreTree` |

### Färdigheter

| Mål | Beskrivning | Var i koden |
|-----|-------------|-------------|
| 10 | Lösa problem med rekursion | `GameEngine.Run()` (13 ronder), `ScoreTree.SumScores()` och `MapLeaves()` |
| 11 | Listor, tupler, funktionella datastrukturer | `ImmutableList<Die>`, `ImmutableDictionary<YahtzeeCategory, int?>`, tuple-returvärden, `ScoreTree` |
| 12 | Högre ordningens funktioner | `Pipe()`, `Select()`, `Where()`, `OrderByDescending()`, `ScoreTree.MapLeaves<T>()` tar `Func<Leaf, T>` |
| 13 | Egna datatyper vid modellering | `Die`, `DiceRoll`, `Player`, `GameState`, `ScoreCard`, `ScoreResult`, `YahtzeeCategory`, `ScoreNode`/`Leaf`/`Branch` |
| 14 | Redogöra skriftligt | Denna README |

### Ansvar och självständighet

| Mål | Beskrivning |
|-----|-------------|
| 15 | Hela projektet är självständigt byggt med funktionella mönster: immutabilitet, rena funktioner, rekursion, HOF, träd |
| 16 | README dokumenterar lösningen med koppling till funktionella tekniker |

---

## Arkitektur

```
Program.cs          – I/O-lager, startar spelet
GameLogic/
  GameEngine.cs     – Rekursiv spelloop, Action<> logger, Lazy<T>
  TurnEngine.cs     – 3-rulls tur, DecideKeep-strategi, yield return
  DiceRoller.cs     – Rena funktioner, Pipe-komposition
  ScoreSelector.cs  – Väljer bästa poängkategori
Scoring/
  ScoringEngine.cs  – Beräknar alla 13 kategorier deklarativt
  ScoreCard.cs      – Immutable scorecard med ImmutableDictionary
  ScoreResult.cs    – Record för poängresultat
Models/
  Die.cs            – Record + enum DiePip
  DiceRoll.cs       – Record med ImmutableList<Die>
  Player.cs         – Record
State/
  GameState.cs      – Immutable spelstatus (record)
DataStructures/
  ScoreTree.cs      – Rekursivt träd med Branch/Leaf records (sum type)
Extensions/
  Pipe.cs           – Funktionell komposition via Func<>
```

## Author

Developed as part of a school assignment in functional programming with C#.

