using System.Collections.Generic;

namespace InventoryReportDecorators.Infrastructure
{
    public static class Seeds
    {
        public static IEnumerable<(string sku, int qty, string location)> Inventory() => new[]
        {
            ("A-100", 12, "A1"),
            ("B-200", 3, "B2"),
            ("C-300", 25, "C3"),
            ("D-400", 7, "A2"),
        };

        public static IEnumerable<(string customer, int visits)> Activity() => new[]
        {
            ("Dana", 12), ("Ivan", 5), ("Sultan", 8), ("Mila", 14)
        };
    }
}
