# Assets: replacing the placeholder visuals

The app currently uses **placeholder artwork**. Each placeholder is swapped out in one of two ways.

## 1. Drop-in images (no code changes)

Add a file with exactly this name to `src/ChemicalSandbox.App/Assets/` and rebuild. The app checks for the
file at startup and uses it automatically; if the file is missing, the placeholder is shown.

| File | Size | Replaces |
|---|---|---|
| `app.ico` | 16–256 px, multi-size `.ico` | The window, taskbar and `.exe` icon. **Overwrite the existing placeholder.** |
| `logo.png` | about 128 × 128, transparent | The blue flask tile in the top-left corner |
| `bench-background.png` | about 1600 × 1000 | The faint blue gradient behind the beaker |
| `Hazards/GHS01.png` … `Hazards/GHS09.png` | about 64 × 64, transparent | The red placeholder diamonds in the chemical details panel |

All `.png` and `.jpg` files under `Assets/` are compiled into the program automatically (see the `<Resource>` line in
`ChemicalSandbox.App.csproj`).

## 2. Drawn artwork (edit XAML)

| What | Where |
|---|---|
| Beaker glass, highlight, hot plate | `Views/BeakerView.xaml`, the shapes marked "PLACEHOLDER ART". Keep the named elements (`LiquidRect`, `SolidPile`, `Foam` and so on), because the code moves them. |
| Flask logo and flame icon shapes | `Themes/Placeholders.xaml` (`FlaskGeometry`, `FlameGeometry`) |
| Bench gradients | `Themes/Placeholders.xaml` (`LabBackdropBrush`, `BenchSurfaceBrush`) |
| Hazard placeholder diamond | `Themes/Placeholders.xaml` (`HazardTemplate`) |
| Colour of each chemical and precipitate | `color` fields in `src/ChemicalSandbox.Core/Data/*.json` |

Vector artwork exported as SVG must be converted to XAML first (for example with Inkscape: *Save As → XAML*),
because WPF cannot display `.svg` files directly.

Record the source and licence of every imported asset in the technical documentation.
