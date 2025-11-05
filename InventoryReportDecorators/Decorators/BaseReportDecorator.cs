using InventoryReportDecorators.Contracts;

namespace InventoryReportDecorators.Decorators
{
    public abstract class BaseReportDecorator : ITextReport
    {
        protected readonly ITextReport _inner;
        protected BaseReportDecorator(ITextReport inner) => _inner = inner;
        public virtual string Render() => _inner.Render();
    }
}
