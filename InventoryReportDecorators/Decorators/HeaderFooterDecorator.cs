using InventoryReportDecorators.Contracts;

namespace InventoryReportDecorators.Decorators
{
    public class HeaderFooterDecorator : BaseReportDecorator
    {
        private readonly string _header;
        private readonly string _footer;
        public HeaderFooterDecorator(ITextReport inner, string header, string footer) : base(inner)
        {
            _header = header; _footer = footer;
        }
        public override string Render()
        {
            var body = base.Render();
            return _header + "\n" + body + "\n" + _footer;
        }
    }
}
