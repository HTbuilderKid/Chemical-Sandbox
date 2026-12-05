# Chemical Sandbox

A simple C# / WPF app for exploring chemical reactions. Pick two chemicals, enter amounts and press **Mix**.
The app tells you what forms: the balanced equation, moles used and made, the limiting reactant,
the pH and colour of the new solution, and the properties of each product.

## How to run

Windows only. Install **Visual Studio 2026** with the **.NET desktop development** workload, open
`ChemicalSandbox.sln` and press **F5**.

Or, with the .NET 10 SDK installed:

```bash
dotnet run --project ChemicalSandbox
```

## Files

| File | What it does |
|---|---|
| `MainWindow.xaml` | The window layout: two chemical pickers, Mix/Clear buttons, history list, result box |
| `MainWindow.xaml.cs` | What happens when you click things: checks the input, calls the mixer, shows the result, saves it |
| `Chemical.cs` | The `Chemical` class: name, formula, state, molar mass, concentration, pH, colour, properties. Converts an amount to moles |
| `Reaction.cs` | The `Reaction`, `Product` and `NoReaction` classes |
| `ChemicalData.cs` | All the data, hardcoded: 17 chemicals, their products, 13 reactions and 5 known "no reaction" pairs |
| `Mixer.cs` | Finds the reaction, works out moles, limiting reactant, products and pH, and writes the report |

## The chemistry the code uses

- **Moles:** solids `grams ÷ molar mass`, solutions `litres × concentration`.
- **Limiting reactant:** for each reactant, `moles ÷ coefficient` = how many times the equation can run.
  The smaller number wins. Products made = `that number × product coefficient`.
- **Mass of a product:** `moles × molar mass`.
- **pH:** each reaction stores the typical pH of its product solution. If extra HCl or NaOH is left over, the
  pH is calculated instead: `pH = −log[H⁺]` or `pH = 14 + log[OH⁻]`.
- **No reaction:** if two chemicals aren't in the reaction list, the app checks the known "no reaction"
  pairs, then says "not in our data".

## Adding a chemical or reaction

1. In `ChemicalData.cs`, copy an existing `Chemical` and change the values.
2. To make it selectable, add it to the `Chemicals` list.
3. For a reaction, copy a `new Reaction { ... }` block in the `Reactions` list and fill in the reactants,
   coefficients, products, equation and text.

## Who did what

| Member | Part |
|---|---|
| Chen | Window and interface (`MainWindow.xaml`, `MainWindow.xaml.cs`) |
| Mohammad | Reaction logic and calculations (`Mixer.cs`, `Reaction.cs`) |
| Daksh | Chemical data, history and saving (`ChemicalData.cs`, `Chemical.cs`, history list, Save button) |

Values are typical figures for school lab solutions. Simplified for learning: not a lab safety reference.
