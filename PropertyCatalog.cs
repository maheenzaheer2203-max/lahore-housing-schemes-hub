namespace LahoreHousingSchemesHub;

public record Listing(string Scheme, string Block, int Marla, string Type, decimal Price);
public record Estimate(decimal Total, decimal Balance, decimal Installment);

public static class PropertyCatalog
{
    private static readonly Listing[] Samples =
    [
        new("Lake City", "M-3", 5, "Residential", 5_000_000),
        new("Lake City", "M-7", 10, "Residential", 9_500_000),
        new("DHA Lahore", "Phase 9 Prism", 10, "Residential", 14_000_000),
        new("Bahria Town Lahore", "Sector C", 5, "Commercial", 16_000_000),
    ];

    public static Listing[] Search(string query, decimal ceiling) =>
        Samples.Where(item => $"{item.Scheme} {item.Block} {item.Marla} {item.Type}"
            .Contains(query.Trim(), StringComparison.OrdinalIgnoreCase) && item.Price <= ceiling).ToArray();

    public static Estimate Calculate(decimal price, decimal charges, decimal downPayment, int terms)
    {
        var total = price + charges;
        if (price < 0 || charges < 0 || downPayment < 0 || downPayment > total || terms < 1)
            throw new ArgumentException("Enter a down payment within the total cost and at least one installment.");
        var balance = total - downPayment;
        return new(total, balance, Math.Round(balance / terms, 2, MidpointRounding.AwayFromZero));
    }
}
