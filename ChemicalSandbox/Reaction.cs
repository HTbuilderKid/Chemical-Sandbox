namespace ChemicalSandbox;

public class Product
{
    public Chemical Chemical { get; set; }
    public int Coefficient { get; set; }
}

// One reaction between two chemicals, with its balanced equation.
public class Reaction
{
    public Chemical Reactant1 { get; set; }
    public int Coefficient1 { get; set; }
    public Chemical Reactant2 { get; set; }
    public int Coefficient2 { get; set; }
    public List<Product> Products { get; set; }

    public string Equation { get; set; }
    public string Type { get; set; }
    public string Observation { get; set; }
    public string Explanation { get; set; }

    // pH and colour of the new solution when both reactants are used up exactly
    public double ProductPh { get; set; }
    public string SolutionColor { get; set; }
}

// Two chemicals that we know do not react, and why.
public class NoReaction
{
    public Chemical Chemical1 { get; set; }
    public Chemical Chemical2 { get; set; }
    public string Reason { get; set; }
}
