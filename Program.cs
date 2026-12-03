namespace LahoreHousingSchemesHub;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Contains("--check"))
        {
            var estimate = PropertyCatalog.Calculate(5_000_000, 0, 1_000_000, 20);
            if (estimate != new Estimate(5_000_000, 4_000_000, 200_000) ||
                PropertyCatalog.Search("lake city", 5_000_000).Length != 1 ||
                PropertyCatalog.Search("missing", 5_000_000).Length != 0)
                throw new InvalidOperationException("Catalog or installment calculation failed.");
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new HubWindow());
    }
}

internal sealed class HubWindow : Form
{
    private readonly DataGridView listings = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = true,
        AllowUserToAddRows = false, RowHeadersVisible = false,
    };

    public HubWindow()
    {
        Text = "Lahore Housing Schemes Hub";
        Width = 1040;
        Height = 600;
        MinimumSize = new Size(850, 400);
        Font = new Font("Segoe UI", 10);
        var search = new TextBox { Width = 220, PlaceholderText = "Scheme, block, size or type" };
        var ceiling = NumberBox(100_000_000, 1_000_000_000);
        var charges = NumberBox(0, 1_000_000_000);
        var down = NumberBox(1_000_000, 1_000_000_000);
        var terms = NumberBox(20, 600);
        terms.Minimum = 1;
        var calculate = new Button { Text = "Estimate", AutoSize = true };
        var compare = new Button { Text = "Compare selected", AutoSize = true };
        var results = new Label { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(0, 8, 0, 0) };
        var filters = Bar(new Label { Text = "Search", AutoSize = true }, search,
            new Label { Text = "Maximum price (PKR)", AutoSize = true }, ceiling, compare);
        var planner = Bar(new Label { Text = "Charges (PKR)", AutoSize = true }, charges,
            new Label { Text = "Down payment (PKR)", AutoSize = true }, down,
            new Label { Text = "Installments", AutoSize = true }, terms, calculate);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), RowCount = 5, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(new Label { Text = "Lahore Housing Schemes Hub | Sample listings", AutoSize = true,
            Font = new Font("Segoe UI", 18, FontStyle.Bold) });
        layout.Controls.Add(filters);
        layout.Controls.Add(listings);
        layout.Controls.Add(planner);
        layout.Controls.Add(results);
        Controls.Add(layout);

        void RefreshListings() => listings.DataSource = PropertyCatalog.Search(search.Text, ceiling.Value);
        search.TextChanged += (_, _) => RefreshListings();
        ceiling.ValueChanged += (_, _) => RefreshListings();
        compare.Click += (_, _) =>
        {
            var selected = listings.SelectedRows.Cast<DataGridViewRow>().Select(row => row.DataBoundItem)
                .OfType<Listing>().ToArray();
            if (selected.Length < 2)
            {
                results.Text = "Hold Ctrl and select at least two listings to compare.";
                return;
            }
            var table = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
            };
            table.Columns.Add("field", "Property details");
            for (var index = 0; index < selected.Length; index++)
                table.Columns.Add($"listing{index}", $"Listing {index + 1}");
            void Row(string label, Func<Listing, string> getValue) =>
                table.Rows.Add(selected.Select(getValue).Prepend(label).Cast<object>().ToArray());
            Row("Scheme", item => item.Scheme);
            Row("Block", item => item.Block);
            Row("Size", item => $"{item.Marla} marla");
            Row("Type", item => item.Type);
            Row("Asking price", item => $"PKR {item.Price:N0}");
            using var window = new Form { Text = "Compare listings", Width = 760, Height = 300 };
            window.Controls.Add(table);
            window.ShowDialog(this);
        };
        calculate.Click += (_, _) =>
        {
            if (listings.CurrentRow?.DataBoundItem is not Listing listing)
            {
                results.Text = "Select a listing to estimate costs.";
                return;
            }
            try
            {
                var estimate = PropertyCatalog.Calculate(listing.Price, charges.Value, down.Value, (int)terms.Value);
                results.Text = $"Estimate in PKR | Asking price {listing.Price:N0} + charges {charges.Value:N0} = {estimate.Total:N0}\n" +
                    $"Down payment {down.Value:N0} | Balance {estimate.Balance:N0} | {terms.Value:N0} installments of approximately {estimate.Installment:N2} | No interest";
            }
            catch (ArgumentException error) { results.Text = error.Message; }
        };
        RefreshListings();
    }

    private static NumericUpDown NumberBox(decimal value, decimal maximum) =>
        new() { Maximum = maximum, Value = value, ThousandsSeparator = true, Width = 120 };

    private static FlowLayoutPanel Bar(params Control[] controls)
    {
        var bar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        bar.Controls.AddRange(controls);
        return bar;
    }
}
