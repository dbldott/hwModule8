using System.Linq;
using System.Collections.Generic;
using InventoryReportDecorators.Contracts;

namespace InventoryReportDecorators.Reports
{
    public class CustomerActivityReport : ITextReport
    {
        private readonly IEnumerable<(string customer, int visits)> _rows;
        public CustomerActivityReport(IEnumerable<(string customer, int visits)> rows) => _rows = rows;
        public string Render() => string.Join("\n", _rows.Select(r => $"{r.customer} | {r.visits}"));
    }
}
