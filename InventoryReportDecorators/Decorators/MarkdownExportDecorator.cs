using InventoryReportDecorators.Contracts;
namespace InventoryReportDecorators.Decorators
{
    public class MarkdownExportDecorator : BaseReportDecorator
    {
        public MarkdownExportDecorator(ITextReport inner) : base(inner) {}
        public override string Render()
        {
            // naive markdown: convert pipes to table cells
            var body = base.Render().Replace(" | ", " | ");
            return "```\n" + body + "\n```";
        }
    }
}
