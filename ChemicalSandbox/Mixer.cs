using System.Text;

namespace ChemicalSandbox;

// The result of one mix: a short title for the history list and the full text report.
public class MixResult
{
    public string Title { get; set; }
    public string Report { get; set; }
    public DateTime Time { get; set; }

    public override string ToString()
    {
        return Time.ToString("HH:mm") + "   " + Title;
    }
}

public static class Mixer
{
    public static MixResult Mix(Chemical a, double amountA, Chemical b, double amountB)
    {
        double molesA = a.GetMoles(amountA);
        double molesB = b.GetMoles(amountB);

        string title = a.Formula + " + " + b.Formula;
        StringBuilder report = new StringBuilder();
        report.AppendLine(title);
        report.AppendLine();
        report.AppendLine("WHAT WENT IN");
        report.AppendLine("  " + a.Name + ": " + amountA + " " + a.Unit + " = " + Round(molesA) + " mol");
        report.AppendLine("  " + b.Name + ": " + amountB + " " + b.Unit + " = " + Round(molesB) + " mol");
        report.AppendLine();

        double volume = GetVolume(a, amountA) + GetVolume(b, amountB);

        Reaction reaction = ChemicalData.FindReaction(a, b);
        if (reaction != null)
            WriteReaction(report, reaction, a, molesA, molesB, volume);
        else
            WriteNoReaction(report, a, b);

        if (volume > 0)
            report.AppendLine("  Total volume: about " + volume + " mL");

        return new MixResult { Title = title, Report = report.ToString(), Time = DateTime.Now };
    }

    static void WriteReaction(StringBuilder report, Reaction reaction, Chemical a, double molesA, double molesB, double volume)
    {
        // Line the amounts up with the order used in the reaction.
        double moles1 = reaction.Reactant1 == a ? molesA : molesB;
        double moles2 = reaction.Reactant1 == a ? molesB : molesA;

        // How many times the equation can "run" with each reactant.
        // The smaller number decides how much product is made (the limiting reactant).
        double times1 = moles1 / reaction.Coefficient1;
        double times2 = moles2 / reaction.Coefficient2;
        double times = Math.Min(times1, times2);

        double left1 = moles1 - times * reaction.Coefficient1;
        double left2 = moles2 - times * reaction.Coefficient2;

        report.AppendLine("REACTION: " + reaction.Type);
        report.AppendLine("  " + reaction.Equation);
        report.AppendLine();
        report.AppendLine("  What you would see: " + reaction.Observation);
        report.AppendLine("  Why: " + reaction.Explanation);
        report.AppendLine();

        report.AppendLine("REACTANTS");
        WriteReactant(report, reaction.Reactant1, moles1, left1, times1 <= times2);
        WriteReactant(report, reaction.Reactant2, moles2, left2, times2 <= times1);
        report.AppendLine();

        report.AppendLine("PRODUCTS");
        foreach (Product product in reaction.Products)
        {
            Chemical c = product.Chemical;
            double moles = times * product.Coefficient;
            double grams = moles * c.MolarMass;
            report.AppendLine("  " + c.Name + " (" + c.Formula + ")");
            report.AppendLine("    Amount made: " + Round(moles) + " mol = " + Round(grams) + " g");
            report.AppendLine("    State: " + c.State + ", colour: " + c.Color);
            report.AppendLine("    " + c.Properties);
        }
        report.AppendLine();

        report.AppendLine("THE NEW SOLUTION");
        report.AppendLine("  Looks: " + reaction.SolutionColor);

        // Find out if a reactant is left over.
        Chemical leftover = null;
        double leftoverMoles = 0;
        if (left1 > 0.000001) { leftover = reaction.Reactant1; leftoverMoles = left1; }
        if (left2 > 0.000001) { leftover = reaction.Reactant2; leftoverMoles = left2; }

        double litres = volume / 1000;
        if (leftover == ChemicalData.HydrochloricAcid && litres > 0)
        {
            // Strong acid left over: pH = -log[H+]
            double ph = -Math.Log10(leftoverMoles / litres);
            report.AppendLine("  pH: about " + ph.ToString("0.0") + " (" + DescribePh(ph) + ", because extra HCl is left over)");
        }
        else if (leftover == ChemicalData.SodiumHydroxide && litres > 0)
        {
            // Strong base left over: pOH = -log[OH-], pH = 14 - pOH
            double ph = 14 + Math.Log10(leftoverMoles / litres);
            report.AppendLine("  pH: about " + ph.ToString("0.0") + " (" + DescribePh(ph) + ", because extra NaOH is left over)");
        }
        else if (leftover != null && leftover.Ph != null && (leftover.Ph < 6 || leftover.Ph > 8))
        {
            string kind = leftover.Ph < 7 ? "acidic" : "basic";
            report.AppendLine("  pH: more " + kind + " than " + reaction.ProductPh + ", because some " + leftover.Name + " is left over");
        }
        else
        {
            report.AppendLine("  pH: about " + reaction.ProductPh + " (" + DescribePh(reaction.ProductPh) + ")");
        }
    }

    static void WriteReactant(StringBuilder report, Chemical c, double moles, double left, bool limiting)
    {
        string line = "  " + c.Formula + ": " + Round(moles) + " mol";
        if (limiting)
            line += ", all used up (limiting reactant)";
        else
            line += ", " + Round(left) + " mol left over";
        report.AppendLine(line);
    }

    static void WriteNoReaction(StringBuilder report, Chemical a, Chemical b)
    {
        if (a == b)
        {
            report.AppendLine("NO REACTION");
            report.AppendLine("  Both are " + a.Name + ". You just have more of the same chemical.");
        }
        else if (a == ChemicalData.Water || b == ChemicalData.Water)
        {
            Chemical other = a == ChemicalData.Water ? b : a;
            report.AppendLine("NO REACTION: dilution");
            report.AppendLine("  Water does not react with " + other.Name + ".");
            if (other.State == "solution")
                report.AppendLine("  It spreads the same amount of " + other.Formula + " through more liquid, so the solution is weaker and its pH moves closer to 7.");
            else
                report.AppendLine("  The solid just sits in (or dissolves into) the water.");
            report.AppendLine();
            report.AppendLine("THE MIXTURE");
            report.AppendLine("  " + other.Name + " in water");
            return;
        }
        else
        {
            NoReaction known = ChemicalData.FindNoReaction(a, b);
            if (known != null)
            {
                report.AppendLine("NO REACTION");
                report.AppendLine("  " + known.Reason);
            }
            else
            {
                report.AppendLine("NOT IN OUR DATA");
                report.AppendLine("  This combination is not included in Chemical Sandbox.");
                report.AppendLine("  That doesn't mean nothing would happen in a real lab.");
            }
        }
        report.AppendLine();

        report.AppendLine("THE MIXTURE");
        report.AppendLine("  " + a.Name + ": " + a.Color);
        report.AppendLine("  " + b.Name + ": " + b.Color);
    }

    // Volume in mL. Solids don't add any volume.
    static double GetVolume(Chemical c, double amount)
    {
        return c.IsSolid ? 0 : amount;
    }

    static string DescribePh(double ph)
    {
        if (ph < 3) return "strongly acidic";
        if (ph < 6.5) return "acidic";
        if (ph <= 7.5) return "neutral";
        if (ph <= 11) return "basic";
        return "strongly basic";
    }

    static string Round(double value)
    {
        return value.ToString("0.####");
    }
}
