using AadhakiloBackOffice.Models;
using QuestPDF.Fluent;
using System.Globalization;

namespace AadhakilobackOffice.Services
{
    public class InvoiceService
    {
        public static async Task<byte[]> GenerateInvoicePdf(GetOrdersDetailsResponse booking)
        {
            CultureInfo culture = new CultureInfo("en-IN");
            culture.NumberFormat.CurrencySymbol = "₹";

            var httpClient = new HttpClient();
            var logoBytes = await httpClient.GetByteArrayAsync("https://aadhakilo.com/images/aadhakilo_logo_transparent.png");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(20);

                    // 🔷 HEADER
                    page.Header().Row(row =>
                    {
                        row.RelativeColumn().Column(col =>
                        {
                            col.Item().Height(50).Image(logoBytes);
                            col.Item().Text("CROPTECH INNOVATIONS PRIVATE LIMITED").Bold().FontSize(11);
                            col.Item().Text("GSTIN 36AAMCC5525F1ZN").FontSize(9);
                            col.Item().Text("FSSAI 23625030001916").FontSize(9);
                            col.Item().Text("Hyderabad, Telangana - 500008").FontSize(9);
                            col.Item().Text("Email: support@aadhakilo.in").FontSize(9);
                            col.Item().Text("Phone: 040-482-12345").FontSize(9);
                        });

                        row.ConstantColumn(220).Column(col =>
                        {
                            col.Item().AlignRight().Text("TAX INVOICE")
                                .Bold().FontSize(18).FontColor("#333");

                            col.Item().AlignRight().Text($"INV-{booking.OrdersDetails.ReferenceID}");
                            col.Item().AlignRight().Text($"Date: {booking.OrdersDetails.OrderPlacedAt.ToString("dd-MM-yyyy")}");
                            col.Item().AlignRight().Text($"Status: {booking.OrdersDetails.DeliveryStatus}");
                            col.Item().AlignRight().Text("Place of Supply: 36");
                            col.Item().AlignRight().Text("Telangana");
                        });
                    });

                    // 🔷 CONTENT CARD
                    page.Content()
                        .PaddingTop(10)
                        .Border(1)
                        .BorderColor("#E0E0E0")
                        .Padding(15)
                        .Column(col =>
                        {
                            col.Spacing(12);

                            // 🧾 BILL TO
                            col.Item().Text("Bill To").Bold().FontSize(12);
                            col.Item().Row(row =>
                            {
                                // 🔹 LEFT SIDE (Name + Phone)
                                row.RelativeColumn().Column(left =>
                                {
                                    left.Spacing(2);

                                    left.Item().Text(t =>
                                    {
                                        t.Span("Name: ").Bold();
                                        t.Span(booking.OrdersDetails.UserName);
                                    });

                                    left.Item().Text(t =>
                                    {
                                        t.Span("Phone: ").Bold();
                                        t.Span(booking.OrdersDetails.PhoneNumber);
                                    });
                                });

                                // 🔹 RIGHT SIDE (Address)
                                row.RelativeColumn().Column(right =>
                                {
                                    right.Item().Text("Address:").Bold();

                                    right.Item().Text(booking.OrdersDetails.SelectedAddress)
                                        .FontSize(10)
                                        .LineHeight(1.3f);
                                });
                            });
                            col.Item().LineHorizontal(1);

                            // 📦 TABLE
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn();     // HSN
                                    columns.RelativeColumn(2);   // Item
                                    columns.RelativeColumn();     // Qty
                                    columns.RelativeColumn();     // Price
                                    columns.RelativeColumn();     // Net
                                    columns.RelativeColumn();     // CGST
                                    columns.RelativeColumn();     // SGST
                                    columns.RelativeColumn();     // Total
                                });

                                // 🔹 HEADER
                                table.Header(header =>
                                {
                                    string bg = "#F5F5F5";

                                    header.Cell().Background(bg).Padding(5).Text("HSN").Bold();
                                    header.Cell().Background(bg).Padding(5).Text("Item").Bold();
                                    header.Cell().Background(bg).Padding(5).Text("Qty").Bold();
                                    header.Cell().Background(bg).Padding(5).Text("Price").Bold();
                                    header.Cell().Background(bg).Padding(5).Text("Net").Bold();
                                    header.Cell().Background(bg).Padding(5).Text("CGST").Bold();
                                    header.Cell().Background(bg).Padding(5).Text("SGST").Bold();
                                    header.Cell().Background(bg).Padding(5).AlignRight().Text("Total").Bold();
                                });

                                var handlingBase = booking.OrdersDetails.HandlingFee;
                                var handlingGstPercent = 18m;

                                var handlingCgst = Math.Round(handlingBase * 0.09m, 2);
                                var handlingSgst = Math.Round(handlingBase * 0.09m, 2);
                                var handlingTotal = handlingBase + handlingCgst + handlingSgst;

                                var deliveryBase = booking.OrdersDetails.DeliveryFee;

                                var deliveryCgst = Math.Round(deliveryBase * 0.09m, 2);
                                var deliverySgst = Math.Round(deliveryBase * 0.09m, 2);
                                var deliveryTotal = deliveryBase + deliveryCgst + deliverySgst;


                                // 🔹 ROWS
                                foreach (var item in booking.OrderProducts)
                                {
                                    var baseAmount = Math.Round(item.TotalPrice, 2);
                                    var cgst = Math.Round(item.CGST ?? 0, 2);
                                    var sgst = Math.Round(item.SGST ?? 0, 2);

                                    var gstPercent = item.GSTPercentage ?? 0;
                                    var halfGst = gstPercent / 2;

                                    var total = baseAmount + cgst + sgst;

                                    table.Cell().Padding(5).Text(item.HSNCode ?? "-");
                                    table.Cell().Padding(5).Text(item.SubCategory);
                                    table.Cell().Padding(5).Text($"{item.Quantity} x {item.Units}");

                                    table.Cell().Padding(5).Text(item.Price.ToString("C", culture));
                                    table.Cell().Padding(5).Text(baseAmount.ToString("C", culture));

                                    // ✅ CGST Compact
                                    table.Cell().Padding(5).Column(c =>
                                    {
                                        c.Item().Text($"{halfGst}%").FontSize(9).FontColor("#666");
                                        c.Item().Text(cgst.ToString("C", culture)).Bold();
                                    });

                                    // ✅ SGST Compact
                                    table.Cell().Padding(5).Column(c =>
                                    {
                                        c.Item().Text($"{halfGst}%").FontSize(9).FontColor("#666");
                                        c.Item().Text(sgst.ToString("C", culture)).Bold();
                                    });

                                    // ✅ TOTAL
                                    table.Cell().Padding(5)
                                        .AlignRight()
                                        .Text(total.ToString("C", culture))
                                        .Bold();
                                }

                                table.Cell().Padding(5).Text("998599"); // SAC
                                table.Cell().Padding(5).Text("Handling Charges");
                                table.Cell().Padding(5).Text("-");
                                table.Cell().Padding(5).Text(handlingBase.ToString("C", culture));
                                table.Cell().Padding(5).Text(handlingBase.ToString("C", culture));

                                table.Cell().Padding(5).Column(c =>
                                {
                                    c.Item().Text("9%").FontSize(9);
                                    c.Item().Text(handlingCgst.ToString("C", culture)).Bold();
                                });

                                table.Cell().Padding(5).Column(c =>
                                {
                                    c.Item().Text("9%").FontSize(9);
                                    c.Item().Text(handlingSgst.ToString("C", culture)).Bold();
                                });

                                table.Cell().Padding(5).AlignRight()
                                    .Text(handlingTotal.ToString("C", culture))
                                    .Bold();

                                table.Cell().Padding(5).Text("996511"); // SAC (Delivery / Transport)
                                table.Cell().Padding(5).Text("Delivery Charges");
                                table.Cell().Padding(5).Text("-");
                                table.Cell().Padding(5).Text(deliveryBase.ToString("C", culture));
                                table.Cell().Padding(5).Text(deliveryBase.ToString("C", culture));

                                table.Cell().Padding(5).Column(c =>
                                {
                                    c.Item().Text("9%").FontSize(9);
                                    c.Item().Text(deliveryCgst.ToString("C", culture)).Bold();
                                });

                                table.Cell().Padding(5).Column(c =>
                                {
                                    c.Item().Text("9%").FontSize(9);
                                    c.Item().Text(deliverySgst.ToString("C", culture)).Bold();
                                });

                                table.Cell().Padding(5).AlignRight()
                                    .Text(deliveryTotal.ToString("C", culture))
                                    .Bold();
                            });

                            col.Item().LineHorizontal(1);

                            col.Item().PaddingTop(10).Text("GST Summary").Bold().FontSize(12);

                            col.Item().Table(summary =>
                            {
                                summary.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(); // HSN
                                    columns.RelativeColumn(); // Taxable
                                    columns.RelativeColumn(); // CGST
                                    columns.RelativeColumn(); // SGST
                                    columns.RelativeColumn(); // Total Tax
                                });

                                // 🔹 Header
                                summary.Header(header =>
                                {
                                    string bg = "#F5F5F5";

                                    header.Cell().Background(bg).Padding(5).Text("HSN Code").Bold();
                                    header.Cell().Background(bg).Padding(5).Text("Taxable Value").Bold();
                                    header.Cell().Background(bg).Padding(5).Text("CGST").Bold();
                                    header.Cell().Background(bg).Padding(5).Text("SGST").Bold();
                                    header.Cell().Background(bg).Padding(5).Text("Total Tax").Bold();
                                });

                                // 🔹 Grouping Items by HSN
                                var grouped = booking.OrderProducts 
                                    .GroupBy(x => x.HSNCode ?? "N/A")
                                    .Select(g => new
                                    {
                                        HSN = g.Key,
                                        Taxable = g.Sum(x => x.TotalPrice),
                                        CGST = g.Sum(x => x.CGST ?? 0),
                                        SGST = g.Sum(x => x.SGST ?? 0)
                                    })
                                    .ToList();

                                // 🔹 Add Handling separately
                                grouped.Add(new
                                {
                                    HSN = "998599",
                                    Taxable = booking.OrdersDetails.HandlingFee,
                                    CGST = Math.Round(booking.OrdersDetails.HandlingFee * 0.09m, 2),
                                    SGST = Math.Round(booking.OrdersDetails.HandlingFee * 0.09m, 2)
                                });

                                grouped.Add(new
                                {
                                    HSN = "996511",
                                    Taxable = booking.OrdersDetails.DeliveryFee,
                                    CGST = Math.Round(booking.OrdersDetails.DeliveryFee * 0.09m, 2),
                                    SGST = Math.Round(booking.OrdersDetails.DeliveryFee * 0.09m, 2)
                                });

                                foreach (var g in grouped)
                                {
                                    var totalTax = g.CGST + g.SGST;

                                    summary.Cell().Padding(5).Text(g.HSN);
                                    summary.Cell().Padding(5).Text(g.Taxable.ToString("C", culture));
                                    summary.Cell().Padding(5).Text(g.CGST.ToString("C", culture));
                                    summary.Cell().Padding(5).Text(g.SGST.ToString("C", culture));
                                    summary.Cell().Padding(5).Text(totalTax.ToString("C", culture));
                                }
                            });

                            col.Item().PaddingTop(10).Row(mainRow =>
                            {
                                // 🔹 LEFT SIDE (Quantity + Words)
                                mainRow.RelativeColumn().Column(left =>
                                {
                                    left.Spacing(5);

                                    var totalItems = booking.OrderProducts.Sum(x => x.Units);

                                    left.Item().Text(t =>
                                    {
                                        t.Span("Total Quantity of Items: ").Bold();
                                        t.Span(totalItems.ToString());
                                    });

                                    left.Item().PaddingTop(5).Text(txt =>
                                    {
                                        txt.Span("Amount in Words: ").Bold();
                                        txt.Span(NumberToWords(booking.OrdersDetails.TotalAmount));
                                    });
                                });

                                // 🔹 RIGHT SIDE (TOTALS)
                                mainRow.ConstantColumn(260).Column(totals =>
                                {
                                    void Row(string label, decimal value)
                                    {
                                        totals.Item().Row(r =>
                                        {
                                            r.RelativeColumn().Text(label);
                                            r.ConstantColumn(110).AlignRight()
                                                .Text(value.ToString("C", culture));
                                        });
                                    }

                                    Row("Item Total", booking.OrdersDetails.ItemAmount);
                                    Row("Handling Fee", booking.OrdersDetails.HandlingFee);
                                    Row("Delivery Fee", booking.OrdersDetails.DeliveryFee);
                                    Row("CGST", booking.OrdersDetails.CGST);
                                    Row("SGST", booking.OrdersDetails.SGST);

                                    totals.Item().Row(r =>
                                    {
                                        r.RelativeColumn().Text("Discount");
                                        r.ConstantColumn(110).AlignRight()
                                            .Text($"- {booking.OrdersDetails.Discount.ToString("C", culture)}");
                                    });


                                    totals.Item().Row(r =>
                                    {
                                        r.RelativeColumn().Text("Round Off");
                                        r.ConstantColumn(110).AlignRight()
                                            .Text(booking.OrdersDetails.roundOff?.ToString("C", culture));
                                    });

                                    // 🔥 FINAL TOTAL
                                    totals.Item()
                                        .PaddingTop(10)
                                        .BorderTop(1)
                                        .PaddingTop(10)
                                        .Row(r =>
                                        {
                                            r.RelativeColumn().Text("TOTAL PAYABLE")
                                                .Bold().FontSize(14);

                                            r.ConstantColumn(110).AlignRight()
                                                .Text(booking.OrdersDetails.TotalAmount.ToString("C", culture))
                                                .Bold()
                                                .FontSize(16)
                                                .FontColor("#2E7D32");
                                        });
                                });
                            });

                            col.Item().AlignRight().PaddingTop(20).Column(sign =>
                            {
                                sign.Item().Text("For Croptech Innovations Pvt Ltd").AlignRight();
                                sign.Item().Height(50);
                                sign.Item().Text("Authorized Signatory").AlignRight().FontSize(10);
                            });

                            col.Item().PaddingTop(10).Text("Terms & Conditions").Bold().FontSize(10);

                            col.Item().Text("1. All sales are final. Perishable goods like fruits, vegetables, meat, and flowers are non-returnable.")
                                .FontSize(9);

                            col.Item().Text("2. Any quality or quantity issues must be reported within 24 hours of delivery.")
                                .FontSize(9);

                            col.Item().Text("3. GST is included as per applicable rates under Indian tax laws.")
                                .FontSize(9);

                            col.Item().Text("4. Handling and delivery charges are non-refundable once the order is fulfilled.")
                                .FontSize(9);

                            col.Item().Text("5. The company is not responsible for delays caused due to unforeseen circumstances (traffic, weather, etc.).")
                                .FontSize(9);

                            col.Item().Text("6. This is a system-generated invoice and does not require a physical signature.")
                                .FontSize(9);

                            col.Item().Text("7. Subject to Hyderabad, Telangana jurisdiction only.")
                                .FontSize(9);

                            col.Item().Text("8. Refunds (if applicable) are processed as per company policy.")
                                .FontSize(9);

                            col.Item().Text("For detailed terms, visit: www.aadhakilo.com")
                                .FontSize(8)
                                .FontColor("#666");

                            col.Item().Text("For support, contact support@aadhakilo.in")
                                .FontSize(8)
                                .FontColor("#666");
                        });

                    // 🔷 FOOTER
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Thank you for shopping with ").FontSize(10);
                        text.Span("Aadhakilo").Bold().FontSize(10);
                    });
                });
            }).GeneratePdf();
        }

        private static string NumberToWords(decimal number)
        {
            if (number == 0)
                return "Zero";

            long intPart = (long)Math.Floor(number);
            int paise = (int)((number - intPart) * 100);

            string words = ConvertToWords(intPart) + " Rupees";

            if (paise > 0)
                words += " and " + ConvertToWords(paise) + " Paise";

            return words + " Only";
        }

        private static string ConvertToWords(long number)
        {
            if (number == 0)
                return "";

            if (number < 20)
            {
                string[] units = { "", "One", "Two", "Three", "Four", "Five", "Six",
            "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve",
            "Thirteen", "Fourteen", "Fifteen", "Sixteen",
            "Seventeen", "Eighteen", "Nineteen" };
                return units[number];
            }

            if (number < 100)
            {
                string[] tens = { "", "", "Twenty", "Thirty", "Forty", "Fifty",
            "Sixty", "Seventy", "Eighty", "Ninety" };
                return tens[number / 10] + " " + ConvertToWords(number % 10);
            }

            if (number < 1000)
                return ConvertToWords(number / 100) + " Hundred " + ConvertToWords(number % 100);

            if (number < 100000)
                return ConvertToWords(number / 1000) + " Thousand " + ConvertToWords(number % 1000);

            if (number < 10000000)
                return ConvertToWords(number / 100000) + " Lakh " + ConvertToWords(number % 100000);

            return ConvertToWords(number / 10000000) + " Crore " + ConvertToWords(number % 10000000);
        }
    }
}
