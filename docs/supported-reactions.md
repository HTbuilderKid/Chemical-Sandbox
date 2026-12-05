# Supported chemicals and reactions

Generated from `src/ChemicalSandbox.Core/Data/*.json`. Every equation is checked for balance by the unit tests.

## Chemicals

| Formula | Name | State | Concentration | Category |
|---|---|---|---|---|
| H₂O | Distilled water | liquid |  | Solvent |
| HCl | Hydrochloric acid | aqueous | 1.0 mol/L | Acid |
| CH₃COOH | Acetic acid (Vinegar) | aqueous | 0.8 mol/L | Acid |
| NaOH | Sodium hydroxide (Lye) | aqueous | 1.0 mol/L | Base |
| NaHCO₃ | Sodium hydrogen carbonate (Baking soda) | solid |  | Carbonate |
| CaCO₃ | Calcium carbonate (Chalk / marble chips) | solid |  | Carbonate |
| Mg | Magnesium (Magnesium ribbon) | solid |  | Metal |
| Zn | Zinc (Zinc granules) | solid |  | Metal |
| Fe | Iron (Iron filings) | solid |  | Metal |
| Cu | Copper (Copper turnings) | solid |  | Metal |
| CuSO₄ | Copper(II) sulfate | aqueous | 0.5 mol/L | Salt solution |
| AgNO₃ | Silver nitrate | aqueous | 0.1 mol/L | Salt solution |
| NaCl | Sodium chloride (Salt water) | aqueous | 1.0 mol/L | Salt solution |
| KI | Potassium iodide | aqueous | 0.5 mol/L | Salt solution |
| Pb(NO₃)₂ | Lead(II) nitrate | aqueous | 0.1 mol/L | Salt solution |
| FeCl₃ | Iron(III) chloride | aqueous | 0.5 mol/L | Salt solution |
| BaCl₂ | Barium chloride | aqueous | 0.5 mol/L | Salt solution |
| Na₂SO₄ | Sodium sulfate | aqueous | 0.5 mol/L | Salt solution |
| ZnSO₄ | Zinc sulfate | aqueous | 0.5 mol/L | Salt solution |
| KNO₃ | Potassium nitrate | aqueous | 0.5 mol/L | Salt solution |
| H₂O₂ | Hydrogen peroxide (3% solution) | aqueous | 0.9 mol/L | Oxidiser |
| MnO₂ | Manganese(IV) oxide | solid |  | Catalyst |

## Reactions

| # | Reaction | Type | Balanced equation | Conditions |
|---|---|---|---|---|
| 1 | Baking soda and vinegar | Acid + carbonate | NaHCO₃(s) + CH₃COOH(aq) → CH₃COONa(aq) + H₂O(l) + CO₂(g) |  |
| 2 | Baking soda and hydrochloric acid | Acid + carbonate | NaHCO₃(s) + HCl(aq) → NaCl(aq) + H₂O(l) + CO₂(g) |  |
| 3 | Calcium carbonate and hydrochloric acid | Acid + carbonate | CaCO₃(s) + 2HCl(aq) → CaCl₂(aq) + H₂O(l) + CO₂(g) |  |
| 4 | Calcium carbonate and vinegar | Acid + carbonate | CaCO₃(s) + 2CH₃COOH(aq) → Ca(CH₃COO)₂(aq) + H₂O(l) + CO₂(g) |  |
| 5 | Magnesium and hydrochloric acid | Metal + acid | Mg(s) + 2HCl(aq) → MgCl₂(aq) + H₂(g) |  |
| 6 | Zinc and hydrochloric acid | Metal + acid | Zn(s) + 2HCl(aq) → ZnCl₂(aq) + H₂(g) |  |
| 7 | Iron and hydrochloric acid | Metal + acid | Fe(s) + 2HCl(aq) → FeCl₂(aq) + H₂(g) |  |
| 8 | Neutralization of hydrochloric acid | Neutralization | HCl(aq) + NaOH(aq) → NaCl(aq) + H₂O(l) |  |
| 9 | Neutralization of vinegar | Neutralization | CH₃COOH(aq) + NaOH(aq) → CH₃COONa(aq) + H₂O(l) |  |
| 10 | Iron displaces copper | Single displacement | Fe(s) + CuSO₄(aq) → FeSO₄(aq) + Cu(s) |  |
| 11 | Zinc displaces copper | Single displacement | Zn(s) + CuSO₄(aq) → ZnSO₄(aq) + Cu(s) |  |
| 12 | Magnesium displaces copper | Single displacement | Mg(s) + CuSO₄(aq) → MgSO₄(aq) + Cu(s) |  |
| 13 | Copper displaces silver | Single displacement | Cu(s) + 2AgNO₃(aq) → Cu(NO₃)₂(aq) + 2Ag(s) |  |
| 14 | Silver chloride precipitate | Precipitation | AgNO₃(aq) + NaCl(aq) → AgCl(s) + NaNO₃(aq) |  |
| 15 | Silver nitrate and hydrochloric acid | Precipitation | AgNO₃(aq) + HCl(aq) → AgCl(s) + HNO₃(aq) |  |
| 16 | Silver iodide precipitate | Precipitation | AgNO₃(aq) + KI(aq) → AgI(s) + KNO₃(aq) |  |
| 17 | Lead(II) iodide: 'golden rain' | Precipitation | Pb(NO₃)₂(aq) + 2KI(aq) → PbI₂(s) + 2KNO₃(aq) |  |
| 18 | Copper(II) hydroxide precipitate | Precipitation | CuSO₄(aq) + 2NaOH(aq) → Cu(OH)₂(s) + Na₂SO₄(aq) |  |
| 19 | Iron(III) hydroxide precipitate | Precipitation | FeCl₃(aq) + 3NaOH(aq) → Fe(OH)₃(s) + 3NaCl(aq) |  |
| 20 | Barium sulfate precipitate | Precipitation | BaCl₂(aq) + Na₂SO₄(aq) → BaSO₄(s) + 2NaCl(aq) |  |
| 21 | Barium chloride and copper(II) sulfate | Precipitation | BaCl₂(aq) + CuSO₄(aq) → BaSO₄(s) + CuCl₂(aq) |  |
| 22 | Catalytic decomposition of hydrogen peroxide | Decomposition | 2H₂O₂(aq) → 2H₂O(l) + O₂(g) | catalyst: KI or MnO₂ |
| 23 | Thermal decomposition of baking soda | Decomposition | 2NaHCO₃(s) → Na₂CO₃(s) + H₂O(g) + CO₂(g) | heat |

## Verified "no reaction" pairs

| Pair | Why |
|---|---|
| Cu + HCl | Copper is below hydrogen in the reactivity series, so it cannot displace hydrogen from the acid. |
| Cu + CH₃COOH | Copper is below hydrogen in the reactivity series, so it does not react with dilute acids. |
| Cu + ZnSO₄ | Copper is less reactive than zinc, so it cannot displace zinc from zinc sulfate. |
| Fe + ZnSO₄ | Iron is less reactive than zinc, so it cannot displace zinc from zinc sulfate. |
| Cu + NaOH | Copper does not react with dilute alkalis such as sodium hydroxide. |
| Mg + NaOH | Magnesium does not react with alkalis such as sodium hydroxide. |
| CaCO₃ + NaOH | Carbonates react with acids, not with bases, so nothing happens. |
| NaCl + KNO₃ | Every possible pairing of these ions (NaCl, NaNO₃, KCl, KNO₃) is soluble, so all the ions simply stay dissolved. |
| NaCl + KI | All the possible products are soluble, so no precipitate forms. |
| NaCl + Na₂SO₄ | Both are soluble sodium salts. No new combination of ions can form. |
| NaCl + ZnSO₄ | All the possible products are soluble, so the ions stay dissolved. |
| HCl + NaCl | Both supply chloride ions. No new substance can form. |
| Na₂SO₄ + KNO₃ | All the possible products are soluble, so the ions stay dissolved. |

Any other combination is reported as **Not included in this simulation**.
