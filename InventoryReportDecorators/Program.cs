using System;
using InventoryReportDecorators.Contracts;
using InventoryReportDecorators.Reports;
using InventoryReportDecorators.Decorators;
using InventoryReportDecorators.Infrastructure;

namespace InventoryReportDecorators
{
    public static class Program
    {
        public static void Main()
        {
            ITextReport inv = new WarehouseReport(Seeds.Inventory());
            inv = new TopNDecorator(inv, 3);
            inv = new HeaderFooterDecorator(inv, "WAREHOUSE REPORT", "END");
            var md = new MarkdownExportDecorator(inv).Render();
            Console.WriteLine(md);

            ITextReport act = new CustomerActivityReport(Seeds.Activity());
            act = new HeaderFooterDecorator(act, "CUSTOMER ACTIVITY", "EOF");
            Console.WriteLine(act.Render());
        }
    }
}
