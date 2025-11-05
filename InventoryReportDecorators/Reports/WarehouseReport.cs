using System;
using System.Linq;
using System.Collections.Generic;
using InventoryReportDecorators.Contracts;

namespace InventoryReportDecorators.Reports
{
    public class WarehouseReport : ITextReport
    {
        private readonly IEnumerable<(string sku, int qty, string location)> _items;
        public WarehouseReport(IEnumerable<(string sku, int qty, string location)> items) => _items = items;
        public string Render() => string.Join("\n", _items.Select(i => $"{i.sku} | {i.qty} | {i.location}"));
    }
}
