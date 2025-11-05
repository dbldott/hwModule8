using System.Linq;
using InventoryReportDecorators.Contracts;

namespace InventoryReportDecorators.Decorators
{
    public class TopNDecorator : BaseReportDecorator
    {
        private readonly int _n;
        public TopNDecorator(ITextReport inner, int n) : base(inner) => _n = n;
        public override string Render()
        {
            var lines = base.Render().Split('\n').Where(l => !string.IsNullOrWhiteSpace(l));
            return string.Join("\n", lines.Take(_n));
        }
    }
}
