
using VendingMachines.Core.Entities;

namespace VendingMachines.Core.Entities;

public class SalesReport
{
    public IReadOnlyList<Sale> Sales { get; }
    public decimal TotalAmount { get; }

    public SalesReport(IReadOnlyList<Sale> sales)
    {
        ArgumentNullException.ThrowIfNull(sales);

        Sales = sales;
        TotalAmount = sales.Sum(sale =>
            (sale.PaidAmount - sale.Change) * sale.Quantity);
    }
}
