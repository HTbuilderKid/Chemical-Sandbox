namespace ChemicalSandbox;

// A substance in the app. Used both for the chemicals you can pick
// and for the products a reaction makes.
public class Chemical
{
    public string Name { get; set; }
    public string Formula { get; set; }

    // "solid", "liquid", "solution" or "gas"
    public string State { get; set; }

    // grams per mole
    public double MolarMass { get; set; }

    // moles per litre (only used for solutions)
    public double Concentration { get; set; }

    // typical pH, or null if it doesn't apply (solids, gases)
    public double? Ph { get; set; }

    public string Color { get; set; }
    public string Properties { get; set; }

    public bool IsSolid
    {
        get { return State == "solid"; }
    }

    // Solids are measured in grams, everything else in millilitres.
    public string Unit
    {
        get { return IsSolid ? "g" : "mL"; }
    }

    public double GetMoles(double amount)
    {
        if (State == "solution")
        {
            // mL -> L, then litres x concentration
            return amount / 1000 * Concentration;
        }

        // Solids: grams / molar mass.
        // Liquids (only water here): 1 mL of water weighs about 1 g, so the same formula works.
        return amount / MolarMass;
    }

    public string GetInfo()
    {
        string info = "Formula: " + Formula + "\n"
                    + "State: " + State + "\n"
                    + "Molar mass: " + MolarMass + " g/mol\n";

        if (State == "solution")
            info += "Concentration: " + Concentration + " mol/L\n";
        if (Ph != null)
            info += "pH: about " + Ph + "\n";

        info += "Colour: " + Color + "\n"
              + Properties;
        return info;
    }

    // This is what the dropdown lists show.
    public override string ToString()
    {
        return Name + " (" + Formula + ")";
    }
}
