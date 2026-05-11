using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AadhakiloBackOffice.Models;

namespace AadhakilobackOffice.Documents
{
    public class InvoiceDocument : IDocument
    {
        private readonly GetOrdersDetailsResponse _model;

        public InvoiceDocument(GetOrdersDetailsResponse model)
        {
            _model = model;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(20);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Content().Column(column =>
                {
                    column.Spacing(10);

                    ComposeHeader(column);
                    ComposeBillingInfo(column);
                    ComposeItemsTable(column);
                    ComposeSummary(column);
                    ComposeFooter(column);
                });
            });
        }

        private void ComposeHeader(ColumnDescriptor column)
        {
            column.Item().Background("#28af30").Padding(10).Row(row =>
            {
                // LEFT SIDE - LOGO
                row.ConstantItem(100).Height(60).Image("wwwroot/images/aadhakilo-logo.png");

                // RIGHT SIDE - COMPANY DETAILS
                row.RelativeItem().AlignRight().Column(col =>
                {
                    col.Item().Text("Croptech Innovations Private Limited")
                        .Bold()
                        .FontSize(14)
                        .FontColor(Colors.White);

                    col.Item().Text("CIN: U46909TS2025PTC195879")
                        .FontColor(Colors.White);

                    col.Item().Text("GST: 36AAMCC5525F1ZN")
                        .FontColor(Colors.White);

                    col.Item().Text("Hyderabad, Telangana - 500008")
                        .FontColor(Colors.White);
                });
            });
        }

        private void ComposeBillingInfo(ColumnDescriptor column)
        {
            column.Item().Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text($"Invoice No: ADKBKGQ{_model.OrdersDetails.OrderPlacedAt:ddMMMyyyy}-{_model.InvoiceID}");
                    col.Item().Text($"Date: {_model.OrdersDetails.OrderPlacedAt:dd-MMM-yyyy}");
                });

                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("Bill To").Bold();
                    col.Item().Text(_model.OrdersDetails.SelectedAddress);
                    col.Item().Text($"Phone: {_model.OrdersDetails.PhoneNumber}");
                });
            });
        }

        private void ComposeItemsTable(ColumnDescriptor column)
        {
            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(30);
                    columns.RelativeColumn(3);
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                table.Header(header =>
                {
                    header.Cell().Text("#").Bold();
                    header.Cell().Text("Item").Bold();
                    header.Cell().Text("Qty").Bold();
                    header.Cell().Text("Units").Bold();
                    header.Cell().Text("SGST").Bold();
                    header.Cell().Text("CGST").Bold();
                    header.Cell().Text("Price").Bold();
                    header.Cell().Text("Total").Bold();
                });

                int i = 1;

                foreach (var item in _model.OrderProducts)
                {
                    table.Cell().Text(i.ToString());
                    table.Cell().Text(item.SubCategory);
                    table.Cell().Text(item.Quantity.ToString());
                    table.Cell().Text(item.Units.ToString());
                    table.Cell().Text(item.SGST?.ToString("0.00"));
                    table.Cell().Text(item.CGST?.ToString("0.00"));
                    table.Cell().Text(item.Price.ToString("0.00"));
                    table.Cell().Text(item.TotalPrice.ToString("0.00"));
                    i++;
                }
            });
        }

        private void ComposeSummary(ColumnDescriptor column)
        {
            column.Item().AlignRight().Column(col =>
            {
                col.Item().Text($"Item Amount: ₹{_model.OrdersDetails.ItemAmount:0.00}");
                col.Item().Text($"Handling Fee: ₹{_model.OrdersDetails.HandlingFee:0.00}");
                col.Item().Text($"Delivery Fee: ₹{_model.OrdersDetails.DeliveryFee:0.00}");
                col.Item().Text($"Discount: ₹{_model.OrdersDetails.Discount:0.00}");
                col.Item().Text($"CGST: ₹{_model.OrdersDetails.CGST:0.00}");
                col.Item().Text($"SGST: ₹{_model.OrdersDetails.SGST:0.00}");
                col.Item().Text($"Total Amount: ₹{_model.OrdersDetails.TotalAmount:0.00}")
                    .Bold().FontSize(12);
            });
        }

        private void ComposeFooter(ColumnDescriptor column)
        {
            column.Item().PaddingTop(10).Text("Terms & Conditions or Payment & Delivery Policy:").Bold();

            column.Item().Text("Full Payment: 100% payment is required in advance before processing and dispatch of items.");
            column.Item().Text("Non-Refundable: All payments made are final and non-refundable under any circumstances.");
            column.Item().Text("Delivery Timeline: Items will be delivered within 24 hours from the time of receipt of payment.");

            column.Item().PaddingTop(10)
                .Background("#28af30")
                .Padding(5)
                .AlignCenter()
                .Text("Thank you for your business!")
                .FontColor(Colors.White)
                .Bold();
        }
    }
}
