namespace ChemicalSandbox;

// All the chemistry data used by the app.
// Molar masses, concentrations, pH values and colours are typical values for school lab solutions.
public static class ChemicalData
{
    // ---------- Chemicals the user can pick ----------

    public static Chemical Water = new Chemical
    {
        Name = "Water", Formula = "H₂O", State = "liquid", MolarMass = 18.02, Ph = 7,
        Color = "colourless",
        Properties = "Clear, odourless liquid. Boils at 100 °C. Dissolves many salts."
    };

    public static Chemical HydrochloricAcid = new Chemical
    {
        Name = "Hydrochloric acid", Formula = "HCl", State = "solution", MolarMass = 36.46, Concentration = 1.0, Ph = 0,
        Color = "colourless",
        Properties = "Strong acid. Corrosive. Reacts with metals, carbonates and bases."
    };

    public static Chemical SodiumHydroxide = new Chemical
    {
        Name = "Sodium hydroxide", Formula = "NaOH", State = "solution", MolarMass = 40.00, Concentration = 1.0, Ph = 14,
        Color = "colourless",
        Properties = "Strong base (alkali). Corrosive and feels soapy. Neutralizes acids."
    };

    public static Chemical AceticAcid = new Chemical
    {
        Name = "Acetic acid (vinegar)", Formula = "CH₃COOH", State = "solution", MolarMass = 60.05, Concentration = 0.8, Ph = 2.4,
        Color = "colourless",
        Properties = "Weak acid that gives vinegar its sour taste and smell."
    };

    public static Chemical SodiumBicarbonate = new Chemical
    {
        Name = "Sodium bicarbonate (baking soda)", Formula = "NaHCO₃", State = "solid", MolarMass = 84.01,
        Color = "white powder",
        Properties = "Used in baking. Fizzes with acids. Mildly basic when dissolved in water."
    };

    public static Chemical CalciumCarbonate = new Chemical
    {
        Name = "Calcium carbonate (chalk)", Formula = "CaCO₃", State = "solid", MolarMass = 100.09,
        Color = "white",
        Properties = "Main part of chalk, limestone and marble. Does not dissolve in water. Fizzes with acids."
    };

    public static Chemical Magnesium = new Chemical
    {
        Name = "Magnesium", Formula = "Mg", State = "solid", MolarMass = 24.31,
        Color = "silvery grey metal",
        Properties = "Light, very reactive metal. Burns with a bright white flame."
    };

    public static Chemical Zinc = new Chemical
    {
        Name = "Zinc", Formula = "Zn", State = "solid", MolarMass = 65.38,
        Color = "bluish-grey metal",
        Properties = "Used to coat steel so it doesn't rust (galvanizing). Reacts steadily with acids."
    };

    public static Chemical Iron = new Chemical
    {
        Name = "Iron", Formula = "Fe", State = "solid", MolarMass = 55.85,
        Color = "dark grey metal",
        Properties = "Magnetic metal, the main part of steel. Rusts in damp air."
    };

    public static Chemical Copper = new Chemical
    {
        Name = "Copper", Formula = "Cu", State = "solid", MolarMass = 63.55,
        Color = "reddish-brown metal",
        Properties = "Unreactive metal and a very good conductor of electricity. Does not react with dilute acids."
    };

    public static Chemical CopperSulfate = new Chemical
    {
        Name = "Copper(II) sulfate", Formula = "CuSO₄", State = "solution", MolarMass = 159.61, Concentration = 0.5, Ph = 4,
        Color = "bright blue",
        Properties = "Blue because of the copper ions. Harmful if swallowed and toxic to water life."
    };

    public static Chemical SilverNitrate = new Chemical
    {
        Name = "Silver nitrate", Formula = "AgNO₃", State = "solution", MolarMass = 169.87, Concentration = 0.1, Ph = 6,
        Color = "colourless",
        Properties = "Used to test for chloride ions. Stains skin black."
    };

    public static Chemical SodiumChloride = new Chemical
    {
        Name = "Sodium chloride (salt water)", Formula = "NaCl", State = "solution", MolarMass = 58.44, Concentration = 1.0, Ph = 7,
        Color = "colourless",
        Properties = "Table salt dissolved in water. Neutral."
    };

    public static Chemical LeadNitrate = new Chemical
    {
        Name = "Lead(II) nitrate", Formula = "Pb(NO₃)₂", State = "solution", MolarMass = 331.2, Concentration = 0.1, Ph = 4,
        Color = "colourless",
        Properties = "Toxic heavy-metal salt. Forms coloured solids with iodide ions."
    };

    public static Chemical PotassiumIodide = new Chemical
    {
        Name = "Potassium iodide", Formula = "KI", State = "solution", MolarMass = 166.00, Concentration = 0.5, Ph = 7,
        Color = "colourless",
        Properties = "Source of iodide ions. Added to table salt as 'iodized salt'."
    };

    public static Chemical BariumChloride = new Chemical
    {
        Name = "Barium chloride", Formula = "BaCl₂", State = "solution", MolarMass = 208.23, Concentration = 0.5, Ph = 7,
        Color = "colourless",
        Properties = "Toxic if swallowed. Used to test for sulfate ions."
    };

    public static Chemical SodiumSulfate = new Chemical
    {
        Name = "Sodium sulfate", Formula = "Na₂SO₄", State = "solution", MolarMass = 142.04, Concentration = 0.5, Ph = 7,
        Color = "colourless",
        Properties = "Neutral salt used in detergents and paper-making."
    };

    // The list shown in the dropdowns.
    public static List<Chemical> Chemicals = new List<Chemical>
    {
        Water, HydrochloricAcid, SodiumHydroxide, AceticAcid, SodiumBicarbonate, CalciumCarbonate,
        Magnesium, Zinc, Iron, Copper, CopperSulfate, SilverNitrate, SodiumChloride,
        LeadNitrate, PotassiumIodide, BariumChloride, SodiumSulfate
    };

    // ---------- Products (only made by reactions, not in the dropdowns) ----------

    static Chemical SaltProduct = new Chemical
    {
        Name = "Sodium chloride", Formula = "NaCl", State = "solution", MolarMass = 58.44,
        Color = "colourless", Properties = "Table salt, dissolved. Neutral."
    };

    static Chemical WaterProduct = new Chemical
    {
        Name = "Water", Formula = "H₂O", State = "liquid", MolarMass = 18.02,
        Color = "colourless", Properties = "Becomes part of the solution."
    };

    static Chemical CarbonDioxide = new Chemical
    {
        Name = "Carbon dioxide", Formula = "CO₂", State = "gas", MolarMass = 44.01,
        Color = "colourless", Properties = "Escapes as bubbles. Turns limewater milky."
    };

    static Chemical Hydrogen = new Chemical
    {
        Name = "Hydrogen", Formula = "H₂", State = "gas", MolarMass = 2.016,
        Color = "colourless", Properties = "Lightest gas. Burns with a squeaky 'pop'."
    };

    static Chemical SodiumAcetate = new Chemical
    {
        Name = "Sodium acetate", Formula = "CH₃COONa", State = "solution", MolarMass = 82.03,
        Color = "colourless", Properties = "Weakly basic salt. Used in reusable hand warmers."
    };

    static Chemical CalciumChloride = new Chemical
    {
        Name = "Calcium chloride", Formula = "CaCl₂", State = "solution", MolarMass = 110.98,
        Color = "colourless", Properties = "Used to melt ice on roads."
    };

    static Chemical MagnesiumChloride = new Chemical
    {
        Name = "Magnesium chloride", Formula = "MgCl₂", State = "solution", MolarMass = 95.21,
        Color = "colourless", Properties = "Soluble salt found in sea water."
    };

    static Chemical ZincChloride = new Chemical
    {
        Name = "Zinc chloride", Formula = "ZnCl₂", State = "solution", MolarMass = 136.29,
        Color = "colourless", Properties = "Soluble salt. Slightly acidic in water."
    };

    static Chemical IronSulfate = new Chemical
    {
        Name = "Iron(II) sulfate", Formula = "FeSO₄", State = "solution", MolarMass = 151.91,
        Color = "pale green", Properties = "Used as an iron supplement and as plant food."
    };

    static Chemical ZincSulfate = new Chemical
    {
        Name = "Zinc sulfate", Formula = "ZnSO₄", State = "solution", MolarMass = 161.47,
        Color = "colourless", Properties = "Used as a zinc supplement."
    };

    static Chemical CopperMetal = new Chemical
    {
        Name = "Copper", Formula = "Cu", State = "solid", MolarMass = 63.55,
        Color = "reddish-brown", Properties = "Forms as a coating or powder on the other metal."
    };

    static Chemical SilverChloride = new Chemical
    {
        Name = "Silver chloride", Formula = "AgCl", State = "solid", MolarMass = 143.32,
        Color = "white", Properties = "Does not dissolve in water (a precipitate). Darkens in sunlight."
    };

    static Chemical SodiumNitrate = new Chemical
    {
        Name = "Sodium nitrate", Formula = "NaNO₃", State = "solution", MolarMass = 84.99,
        Color = "colourless", Properties = "Soluble salt used in fertilizers."
    };

    static Chemical CopperHydroxide = new Chemical
    {
        Name = "Copper(II) hydroxide", Formula = "Cu(OH)₂", State = "solid", MolarMass = 97.56,
        Color = "pale blue", Properties = "Jelly-like solid that does not dissolve in water (a precipitate)."
    };

    static Chemical SodiumSulfateProduct = new Chemical
    {
        Name = "Sodium sulfate", Formula = "Na₂SO₄", State = "solution", MolarMass = 142.04,
        Color = "colourless", Properties = "Neutral salt, stays dissolved."
    };

    static Chemical LeadIodide = new Chemical
    {
        Name = "Lead(II) iodide", Formula = "PbI₂", State = "solid", MolarMass = 461.01,
        Color = "bright yellow", Properties = "Toxic solid that does not dissolve in cold water (a precipitate)."
    };

    static Chemical PotassiumNitrate = new Chemical
    {
        Name = "Potassium nitrate", Formula = "KNO₃", State = "solution", MolarMass = 101.10,
        Color = "colourless", Properties = "Soluble salt used in fertilizers."
    };

    static Chemical BariumSulfate = new Chemical
    {
        Name = "Barium sulfate", Formula = "BaSO₄", State = "solid", MolarMass = 233.39,
        Color = "white", Properties = "Extremely insoluble. Used in 'barium meals' for X-rays."
    };

    // ---------- Reactions ----------

    public static List<Reaction> Reactions = new List<Reaction>
    {
        new Reaction
        {
            Reactant1 = HydrochloricAcid, Coefficient1 = 1, Reactant2 = SodiumHydroxide, Coefficient2 = 1,
            Products = new List<Product>
            {
                new Product { Chemical = SaltProduct, Coefficient = 1 },
                new Product { Chemical = WaterProduct, Coefficient = 1 }
            },
            Equation = "HCl + NaOH → NaCl + H₂O",
            Type = "Neutralization",
            Observation = "No visible change, but the mixture gets warm.",
            Explanation = "Hydrogen ions from the acid join hydroxide ions from the base to make water. Only dissolved salt is left.",
            ProductPh = 7, SolutionColor = "colourless"
        },
        new Reaction
        {
            Reactant1 = AceticAcid, Coefficient1 = 1, Reactant2 = SodiumHydroxide, Coefficient2 = 1,
            Products = new List<Product>
            {
                new Product { Chemical = SodiumAcetate, Coefficient = 1 },
                new Product { Chemical = WaterProduct, Coefficient = 1 }
            },
            Equation = "CH₃COOH + NaOH → CH₃COONa + H₂O",
            Type = "Neutralization",
            Observation = "No visible change. The mixture warms slightly.",
            Explanation = "The base neutralizes the weak acid. The sodium acetate left over is slightly basic, so the pH ends up a little above 7.",
            ProductPh = 9, SolutionColor = "colourless"
        },
        new Reaction
        {
            Reactant1 = SodiumBicarbonate, Coefficient1 = 1, Reactant2 = AceticAcid, Coefficient2 = 1,
            Products = new List<Product>
            {
                new Product { Chemical = SodiumAcetate, Coefficient = 1 },
                new Product { Chemical = WaterProduct, Coefficient = 1 },
                new Product { Chemical = CarbonDioxide, Coefficient = 1 }
            },
            Equation = "NaHCO₃ + CH₃COOH → CH₃COONa + H₂O + CO₂",
            Type = "Acid + carbonate",
            Observation = "Lots of fizzing as carbon dioxide gas escapes. The powder disappears.",
            Explanation = "Acids react with carbonates to make a salt, water and carbon dioxide. This is the classic 'volcano' experiment.",
            ProductPh = 8, SolutionColor = "colourless"
        },
        new Reaction
        {
            Reactant1 = SodiumBicarbonate, Coefficient1 = 1, Reactant2 = HydrochloricAcid, Coefficient2 = 1,
            Products = new List<Product>
            {
                new Product { Chemical = SaltProduct, Coefficient = 1 },
                new Product { Chemical = WaterProduct, Coefficient = 1 },
                new Product { Chemical = CarbonDioxide, Coefficient = 1 }
            },
            Equation = "NaHCO₃ + HCl → NaCl + H₂O + CO₂",
            Type = "Acid + carbonate",
            Observation = "Fast fizzing. The powder dissolves.",
            Explanation = "The same kind of reaction as baking soda and vinegar, but faster because hydrochloric acid is a strong acid. Antacid tablets work this way.",
            ProductPh = 6, SolutionColor = "colourless"
        },
        new Reaction
        {
            Reactant1 = CalciumCarbonate, Coefficient1 = 1, Reactant2 = HydrochloricAcid, Coefficient2 = 2,
            Products = new List<Product>
            {
                new Product { Chemical = CalciumChloride, Coefficient = 1 },
                new Product { Chemical = WaterProduct, Coefficient = 1 },
                new Product { Chemical = CarbonDioxide, Coefficient = 1 }
            },
            Equation = "CaCO₃ + 2HCl → CaCl₂ + H₂O + CO₂",
            Type = "Acid + carbonate",
            Observation = "Steady fizzing. The chalk slowly disappears.",
            Explanation = "Each calcium carbonate needs two HCl, which is why the equation has a 2. Acid rain damages marble statues the same way.",
            ProductPh = 6, SolutionColor = "colourless"
        },
        new Reaction
        {
            Reactant1 = Magnesium, Coefficient1 = 1, Reactant2 = HydrochloricAcid, Coefficient2 = 2,
            Products = new List<Product>
            {
                new Product { Chemical = MagnesiumChloride, Coefficient = 1 },
                new Product { Chemical = Hydrogen, Coefficient = 1 }
            },
            Equation = "Mg + 2HCl → MgCl₂ + H₂",
            Type = "Metal + acid",
            Observation = "Fast bubbling. The metal disappears and the mixture gets hot.",
            Explanation = "Magnesium is more reactive than hydrogen, so it takes hydrogen's place in the acid. Hydrogen gas is released.",
            ProductPh = 7, SolutionColor = "colourless"
        },
        new Reaction
        {
            Reactant1 = Zinc, Coefficient1 = 1, Reactant2 = HydrochloricAcid, Coefficient2 = 2,
            Products = new List<Product>
            {
                new Product { Chemical = ZincChloride, Coefficient = 1 },
                new Product { Chemical = Hydrogen, Coefficient = 1 }
            },
            Equation = "Zn + 2HCl → ZnCl₂ + H₂",
            Type = "Metal + acid",
            Observation = "Steady bubbling from the zinc.",
            Explanation = "Zinc is more reactive than hydrogen, so it replaces hydrogen in the acid. It is slower than magnesium because zinc is less reactive.",
            ProductPh = 5, SolutionColor = "colourless"
        },
        new Reaction
        {
            Reactant1 = Iron, Coefficient1 = 1, Reactant2 = CopperSulfate, Coefficient2 = 1,
            Products = new List<Product>
            {
                new Product { Chemical = IronSulfate, Coefficient = 1 },
                new Product { Chemical = CopperMetal, Coefficient = 1 }
            },
            Equation = "Fe + CuSO₄ → FeSO₄ + Cu",
            Type = "Displacement",
            Observation = "Reddish-brown copper coats the iron. The blue colour fades to pale green.",
            Explanation = "Iron is more reactive than copper, so it pushes the copper out of its compound.",
            ProductPh = 4, SolutionColor = "pale green"
        },
        new Reaction
        {
            Reactant1 = Zinc, Coefficient1 = 1, Reactant2 = CopperSulfate, Coefficient2 = 1,
            Products = new List<Product>
            {
                new Product { Chemical = ZincSulfate, Coefficient = 1 },
                new Product { Chemical = CopperMetal, Coefficient = 1 }
            },
            Equation = "Zn + CuSO₄ → ZnSO₄ + Cu",
            Type = "Displacement",
            Observation = "The zinc turns reddish-brown and the blue solution becomes colourless.",
            Explanation = "Zinc is more reactive than copper, so it replaces the copper. The blue colour goes because the copper ions become copper metal.",
            ProductPh = 5, SolutionColor = "colourless"
        },
        new Reaction
        {
            Reactant1 = SilverNitrate, Coefficient1 = 1, Reactant2 = SodiumChloride, Coefficient2 = 1,
            Products = new List<Product>
            {
                new Product { Chemical = SilverChloride, Coefficient = 1 },
                new Product { Chemical = SodiumNitrate, Coefficient = 1 }
            },
            Equation = "AgNO₃ + NaCl → AgCl + NaNO₃",
            Type = "Precipitation",
            Observation = "A thick white solid forms straight away.",
            Explanation = "Silver chloride does not dissolve in water, so it appears as a solid (a precipitate). This is the standard test for chloride ions.",
            ProductPh = 7, SolutionColor = "colourless liquid with a white solid"
        },
        new Reaction
        {
            Reactant1 = CopperSulfate, Coefficient1 = 1, Reactant2 = SodiumHydroxide, Coefficient2 = 2,
            Products = new List<Product>
            {
                new Product { Chemical = CopperHydroxide, Coefficient = 1 },
                new Product { Chemical = SodiumSulfateProduct, Coefficient = 1 }
            },
            Equation = "CuSO₄ + 2NaOH → Cu(OH)₂ + Na₂SO₄",
            Type = "Precipitation",
            Observation = "A pale blue, jelly-like solid forms and the liquid loses its colour.",
            Explanation = "Copper ions join hydroxide ions to make copper hydroxide, which does not dissolve. The colour moves from the liquid into the solid.",
            ProductPh = 7, SolutionColor = "colourless liquid with a pale blue solid"
        },
        new Reaction
        {
            Reactant1 = LeadNitrate, Coefficient1 = 1, Reactant2 = PotassiumIodide, Coefficient2 = 2,
            Products = new List<Product>
            {
                new Product { Chemical = LeadIodide, Coefficient = 1 },
                new Product { Chemical = PotassiumNitrate, Coefficient = 2 }
            },
            Equation = "Pb(NO₃)₂ + 2KI → PbI₂ + 2KNO₃",
            Type = "Precipitation",
            Observation = "A bright yellow solid appears instantly.",
            Explanation = "Each lead ion needs two iodide ions to make lead iodide, which does not dissolve in cold water.",
            ProductPh = 7, SolutionColor = "colourless liquid with a bright yellow solid"
        },
        new Reaction
        {
            Reactant1 = BariumChloride, Coefficient1 = 1, Reactant2 = SodiumSulfate, Coefficient2 = 1,
            Products = new List<Product>
            {
                new Product { Chemical = BariumSulfate, Coefficient = 1 },
                new Product { Chemical = SaltProduct, Coefficient = 2 }
            },
            Equation = "BaCl₂ + Na₂SO₄ → BaSO₄ + 2NaCl",
            Type = "Precipitation",
            Observation = "A fine white solid makes the liquid cloudy.",
            Explanation = "Barium sulfate is one of the least soluble salts there is. This is the standard test for sulfate ions.",
            ProductPh = 7, SolutionColor = "colourless liquid with a white solid"
        }
    };

    // ---------- Pairs we know do not react ----------

    public static List<NoReaction> NoReactions = new List<NoReaction>
    {
        new NoReaction { Chemical1 = Copper, Chemical2 = HydrochloricAcid, Reason = "Copper is less reactive than hydrogen, so it cannot replace hydrogen in the acid." },
        new NoReaction { Chemical1 = Copper, Chemical2 = AceticAcid, Reason = "Copper is less reactive than hydrogen, so it does not react with dilute acids." },
        new NoReaction { Chemical1 = Copper, Chemical2 = SodiumHydroxide, Reason = "Copper does not react with alkalis such as sodium hydroxide." },
        new NoReaction { Chemical1 = SodiumChloride, Chemical2 = PotassiumIodide, Reason = "All the possible new salts are soluble, so the ions just stay dissolved." },
        new NoReaction { Chemical1 = SodiumChloride, Chemical2 = SodiumSulfate, Reason = "Both are soluble sodium salts. No new substance can form." }
    };

    // Finds the reaction between two chemicals, in either order. Returns null if there isn't one.
    public static Reaction FindReaction(Chemical a, Chemical b)
    {
        foreach (Reaction reaction in Reactions)
        {
            if ((reaction.Reactant1 == a && reaction.Reactant2 == b) ||
                (reaction.Reactant1 == b && reaction.Reactant2 == a))
            {
                return reaction;
            }
        }
        return null;
    }

    public static NoReaction FindNoReaction(Chemical a, Chemical b)
    {
        foreach (NoReaction pair in NoReactions)
        {
            if ((pair.Chemical1 == a && pair.Chemical2 == b) ||
                (pair.Chemical1 == b && pair.Chemical2 == a))
            {
                return pair;
            }
        }
        return null;
    }
}
