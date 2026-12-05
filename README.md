# Chemical Sandbox

An educational desktop app for exploring chemical reactions in a virtual lab. Pick chemicals from a catalog,
add measured amounts to a beaker, and press **Mix**. The app shows what happens, the balanced equation,
the amounts used and produced, the pH, and a plain-language explanation.

Built with **C# / .NET 10 / WPF**, using the built-in Fluent theme (light and dark).

> Simplified simulation for learning. Not a laboratory safety reference.

## Running it

Requirements: Windows 10 or 11, and Visual Studio 2026 with the **.NET desktop development**
workload, or the [.NET 10 SDK](https://dotnet.microsoft.com/download).

- **Visual Studio:** open `ChemicalSandbox.sln`, set **ChemicalSandbox.App** as the startup project and press F5.
- **Command line:**

  ```bash
  dotnet run --project src/ChemicalSandbox.App
  ```

Run the tests (these also work on macOS and Linux):

```bash
dotnet test
```

## What it can do

- **22 chemicals** and **23 verified reactions** (acid + carbonate, metal + acid, neutralization, displacement,
  precipitation, decomposition). Full list: [docs/supported-reactions.md](docs/supported-reactions.md).
- Six possible results: reaction, verified **no reaction**, **conditions not met** (needs heat or a catalyst),
  nothing to react with, empty beaker, and **not included in this simulation**.
- Amounts in grams (solids) or mL (solutions of fixed concentration). Calculates moles, the **limiting reactant**,
  leftovers and the mass of each product.
- **pH estimate** with a universal-indicator scale. The indicator can also colour the beaker, which works as a
  simple titration as you pour.
- Animations: bubbles, foam, falling precipitate, colour changes, metal dissolving, metal deposits, hot-plate glow.
- Search by name, everyday name or formula (`CuSO4` and `CuSO₄` both work), plus a state filter.
- Automatic **history** of every mix, and **Save / Open** of experiments as `.chemlab` files.
- Keyboard shortcuts: Ctrl+M Mix, Ctrl+R Reset, Ctrl+S Save, Ctrl+O Open, Ctrl+N New, Enter to add.

## Project structure

```
ChemicalSandbox.sln
src/
  ChemicalSandbox.Core/     Chemistry logic, data and storage. No WPF, so it is fully unit-tested.
    Data/                   chemicals.json, reactions.json, loader and search
    Chemistry/              formula parsing, molar mass, equations, pH, colours
    Lab/                    reaction engine, stoichiometry, lab session (all experiment rules)
    Persistence/            history and .chemlab files
  ChemicalSandbox.App/      WPF interface (MVVM with CommunityToolkit.Mvvm)
    MainWindow.xaml         the single lab screen
    Views/                  BeakerView (drawing + animations), PhScaleBar
    ViewModels/             MainViewModel and the view models it uses
    Themes/                 shared styles and all placeholder visuals
    Assets/                 icon and images (see Assets/README.md)
tests/
  ChemicalSandbox.Tests/    xUnit tests for everything in Core
docs/
  supported-reactions.md
```

The interface never contains chemistry rules. It calls `LabSession` in Core and redraws from the result,
so every rule can be tested without opening a window.

## Where each proposal feature lives

| # | Feature | Owner | Main files |
|---|---|---|---|
| 1 | Laboratory interface | Chen | `MainWindow.xaml`, `Themes/Styles.xaml` |
| 2 | Virtual beaker rendering | Chen | `Views/BeakerView.xaml(.cs)` |
| 3 | Reaction animations | Chen | `Views/BeakerView.xaml.cs` (`PlayReaction`) |
| 4 | Chemical selection workflow | Chen | `MainViewModel` (Add/Remove), catalog list in `MainWindow.xaml` |
| 5 | Quantity and reset controls | Chen | `MainViewModel` (amount, Reset), `LabSession.Add` limits |
| 6 | Reaction-matching engine | Mohammad | `Core/Lab/ReactionEngine.cs` |
| 7 | Product and equation reporting | Mohammad | `Core/Chemistry/EquationBuilder.cs`, `ResultViewModel` |
| 8 | Amount calculations | Mohammad | `Core/Lab/StoichiometryCalculator.cs`, `Core/Chemistry/FormulaParser.cs` |
| 9 | Reaction-result states | Mohammad | `ResultKind` in `Core/Lab/ReactionResult.cs` |
| 10 | Reaction-condition rules | Mohammad | `ReactionConditions` (heat, catalyst), `ReactionEngine.ConditionsMet` |
| 11 | Chemical catalog | Daksh | `Core/Data/chemicals.json`, `Core/Models/Chemical.cs` |
| 12 | Search and filtering | Daksh | `Core/Data/CatalogSearch.cs` |
| 13 | Reaction explanation panel | Daksh | `explanation` / `funFact` in `reactions.json`, Results tab |
| 14 | Experiment history | Daksh | `Core/Persistence/HistoryStore.cs`, History tab |
| 15 | Save/load experiments | Daksh | `Core/Persistence/ExperimentFile.cs` |

## Data format

Chemicals (`chemicals.json`):

```json
{ "id": "copper-sulfate", "name": "Copper(II) sulfate", "formula": "CuSO4", "state": "aqueous",
  "concentration": 0.5, "ph": 4, "color": "#2F7FD8", "category": "Salt solution",
  "description": "…", "hazards": [ "GHS07", "GHS09" ] }
```

Reactions (`reactions.json`):

```json
{ "id": "iron-copper-sulfate", "name": "Iron displaces copper", "type": "Single displacement",
  "reactants": [ { "chemicalId": "iron", "coefficient": 1 }, { "chemicalId": "copper-sulfate", "coefficient": 1 } ],
  "products":  [ { "formula": "FeSO4", "name": "Iron(II) sulfate", "state": "aqueous", "coefficient": 1 },
                 { "formula": "Cu", "name": "Copper", "state": "solid", "coefficient": 1, "color": "#B5562F" } ],
  "conditions": { "requiresHeat": false, "catalystIds": [] },
  "effects": [ "deposit", "colorChange" ], "solutionColorAfter": "#A9D3B0",
  "observation": "…", "explanation": "…", "funFact": "…" }
```

Formulas use plain digits (`CuSO4`); the app adds subscripts. Molar masses are calculated from the formulas.
When the app starts, it checks every reaction for balance and for unknown chemicals, and the tests check the same.
To add a reaction, edit the JSON and run `dotnet test`.

Effects: `bubbles`, `precipitate`, `colorChange`, `foam`, `dissolveSolid`, `deposit`.

Saved experiments (`.chemlab`) and history (`%LOCALAPPDATA%\ChemicalSandbox\history.json`) are JSON as well.
