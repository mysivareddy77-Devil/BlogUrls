using System.Text.Json;
using AadhakiloBackOffice.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;
using AadhakilobackOffice.Models;
using System.ComponentModel.DataAnnotations;
using AadhakilobackOffice.Services;
using AadhakilobackOffice.Documents;
using QuestPDF.Infrastructure;
using QuestPDF.Fluent;

namespace AadhakiloBackOffice.Pages
{
    [Authorize(Roles = "Admin,Agent")]
    public class OrderDetailsModel : PageModel
    {
        // Bindable properties for form inputs
        [BindProperty] public string NewStatus { get; set; }
        [BindProperty] public long OrderID { get; set; }
        [BindProperty] public bool IsEmailSent { get; set; }
        [BindProperty] public bool IsWhatsAppSent { get; set; }
        [BindProperty] public bool IsSMSSent { get; set; }
        [BindProperty] public bool PaymentStatus { get; set; } = false;
        [BindProperty] public string NoteContent { get; set; }
        [BindProperty]
        [Required(ErrorMessage = "At least one product must be added")]
        [MinLength(1, ErrorMessage = "At least one product must be added")]
        public List<BookingProduct> BookingProducts { get; set; } = new List<BookingProduct>
        {
            new BookingProduct() // start with one empty product row
        };
        public string Message { get; set; } = string.Empty;

        // Order and note data
        public GetOrdersDetailsResponse getOrderDetails { get; set; }
        public RazorpayOrder razorpayOrder { get; set; }
        public List<Note> ExistingNotes { get; set; } = new();

        private readonly APIService _apiService;
        [BindProperty]
        public decimal HandlingFee { get; set; }

        [BindProperty]
        public decimal DeliveryFee { get; set; }

        [BindProperty]
        public decimal Discount { get; set; }
        public OrderDetailsModel(APIService apiService)
        {
            _apiService = apiService;
        }

        // Initial page load
        public async Task<IActionResult> OnGetAsync(long OrderID)
        {
            this.OrderID = OrderID;

            await GetOrdersDetails();  // Load order info
            await LoadNotes();          // Load notes

            return Page();
        }

        // Load notes for the order
        private async Task LoadNotes()
        {
            var responseContent = await _apiService.GetAPI($"GetNotes/{OrderID}");
            ExistingNotes = JsonSerializer.Deserialize<List<Note>>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }

        // Handle payment status check POST
        public async Task<IActionResult> OnPostCheckPaymentStatusAsync()
        {
            try
            {
                await PaymentStatusCheck();
            }
            catch
            {
                TempData["NotificationStatus"] = "Failed to fetch payment status.";
                TempData["NotificationType"] = "warning";

            }

            return RedirectToPage(new { OrderID }); // Redirect to avoid ?handler in URL
        }

        // Call API to check payment
        private async Task PaymentStatusCheck()
        {
            try
            {
                if (getOrderDetails == null)
                {
                    await GetOrdersDetails();
                }

                var transId = getOrderDetails.OrdersDetails.PaymentTransID;
                var responseContent = await _apiService.GetAPI($"RazorPayPaymentStatus/{transId}");
                razorpayOrder = JsonSerializer.Deserialize<RazorpayOrder>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }); 

                if (razorpayOrder != null && razorpayOrder.Status == "paid")
                {
                    PaymentStatus = true;
                    TempData["NotificationStatus"] = "Payment status: Paid.";
                    TempData["NotificationType"] = "success";

                }
                else
                {
                    TempData["NotificationStatus"] = "Payment not completed yet.";
                    TempData["NotificationType"] = "danger";

                }
            }
            catch { }
        }

        // Load order info and communication logs
        private async Task GetOrdersDetails()
        {
            try
            {
                var responseContent = await _apiService.GetAPI($"GetOrdersDetails/{OrderID}");
                getOrderDetails = JsonSerializer.Deserialize<GetOrdersDetailsResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (getOrderDetails != null)
                {
                    // Set initial payment flag if delivered or placed
                    if (getOrderDetails.OrdersDetails.DeliveryStatus == "Order Placed" || getOrderDetails.OrdersDetails.DeliveryStatus == "Order Delivered")
                    {
                        PaymentStatus = true;
                    }
                    else
                    {
                        await PaymentStatusCheck();
                    }

                    // Set communication flags
                    if (getOrderDetails.communicationLog != null)
                    {
                        IsEmailSent = getOrderDetails.communicationLog.isEmailSent;
                        IsWhatsAppSent = getOrderDetails.communicationLog.isWhatsAppSent;
                        IsSMSSent = getOrderDetails.communicationLog.isSMSSent;
                    }
                }
                else
                {
                    Message = "No data available";
                }
            }
            catch
            {

            }
        }

        // Handle delivery status update POST
        public async Task<IActionResult> OnPostUpdateStatusAsync()
        {
            if (OrderID <= 0 || string.IsNullOrWhiteSpace(NewStatus))
            {
                Message = "Invalid order ID or status.";
                return RedirectToPage(new { OrderID });
            }

            try
            {
                var payload = new
                {
                    OrderID = OrderID,
                    DeliveryStatus = NewStatus
                };

                var response = await _apiService.PostAPI("UpdateDeliveryStatus", payload);
                await GetOrdersDetails(); // Reload updated order
            }
            catch
            {
                Message = "Failed to update status.";
            }

            return RedirectToPage(new { OrderID });
        }
        public async Task<IActionResult> OnPostUpdateChargesAsync()
        {
            await GetOrdersDetails();

            decimal itemAmount = 0;
            decimal totalCGST = 0;
            decimal totalSGST = 0;

            if (getOrderDetails?.OrderProducts != null)
            {
                foreach (var orderProd in getOrderDetails.OrderProducts)
                {
                    itemAmount += orderProd.TotalPrice;

                    totalCGST += orderProd.CGST ?? 0;
                    totalSGST += orderProd.SGST ?? 0;
                }
            }

            decimal totalAmount =
                itemAmount +
                HandlingFee +
                DeliveryFee +
                totalCGST +
                totalSGST -
                Discount;

            var updatePayload = new
            {
                OrderID = OrderID,
                ItemAmount = itemAmount,
                HandlingFee = HandlingFee,
                DeliveryFee = DeliveryFee,
                CGST = totalCGST,
                SGST = totalSGST,
                Discount = Discount,
                TotalAmount = totalAmount
            };

            await _apiService.PostAPI("UpdateOrderAmounts", updatePayload);

            TempData["NotificationStatus"] = "Charges updated successfully!";
            TempData["NotificationType"] = "success";

            return RedirectToPage(new { OrderID });
        }
        // Handle sending communication (email/sms/whatsapp)
        public async Task<IActionResult> OnPostSendNotificationAsync()
        {
            try
            {
                if (!IsEmailSent && !IsWhatsAppSent && !IsSMSSent)
                {
                    Message = "Please select at least one option (Email, WhatsApp, or SMS).";
                    await GetOrdersDetails();
                    return Page();
                }

                if (getOrderDetails == null)
                {
                    await GetOrdersDetails();
                }

                var DeliveryStatus = getOrderDetails.OrdersDetails.DeliveryStatus;

                if (DeliveryStatus == "Order Placed")
                {
                    var payload = new
                    {
                        OrderID = OrderID,
                        isEmailSent = IsEmailSent,
                        isWhatsAppSent = IsWhatsAppSent,
                        isSMSSent = IsSMSSent
                    };

                    var response = await _apiService.PostAPI("SendOrderDetails", payload);
                    TempData["NotificationStatus"] = "Notification sent successfully.";
                    TempData["NotificationType"] = "success";

                }
                else
                {
                    TempData["NotificationStatus"] = $"Notification blocked. This action is only allowed when the delivery status is 'Order Placed'. Current status: '{DeliveryStatus}'.";
                    TempData["NotificationType"] = "warning";

                }
            }
            catch
            {
                TempData["NotificationStatus"] = "Failed to send notification.";
                TempData["NotificationType"] = "danger";

            }

            return RedirectToPage(new { OrderID });
        }

        // Handle saving a new note
        public async Task<IActionResult> OnPostSaveNoteAsync()
        {
            if (!string.IsNullOrWhiteSpace(NoteContent))
            {
                var agentName = User.Identity?.Name;

                var note = new Note
                {
                    OrderID = OrderID,
                    AgentName = agentName,
                    Notes = NoteContent
                };

                var response = await _apiService.PostAPI("InsertNotes", note);
                TempData["NotificationStatus"] = "Note saved successfully!";
                TempData["NotificationType"] = "success";

            }

            return RedirectToPage(new { OrderID });
        }

        public async Task<IActionResult> OnPostAddProductsAsync()
        {
            decimal itemAmount = 0;
            decimal totalCGST = 0;
            decimal totalSGST = 0;

            foreach (var product in BookingProducts)
            {
                product.BookingID = OrderID;

                // Product total
                product.TotalPrice = product.Units * product.Price;
            }

            // Save products first
            var response = await _apiService.PostAPI("AddBookingProduct", BookingProducts);

            // Get existing order details
            await GetOrdersDetails();

            var order = getOrderDetails.OrdersDetails;

            // Existing charges
            decimal handlingFee = order.HandlingFee;
            decimal deliveryFee = order.DeliveryFee;
            decimal discount = order.Discount;

            if (getOrderDetails != null)
            {
                if (getOrderDetails.OrderProducts != null)
                {
                    foreach (var orderProd in getOrderDetails.OrderProducts)
                    {
                        itemAmount += orderProd.TotalPrice;

                        totalCGST += orderProd.CGST ?? 0;
                        totalSGST += orderProd.SGST ?? 0;
                    }
                }
            }

            // New calculations
            decimal totalAmount =
            itemAmount +
            handlingFee +
            deliveryFee +
            totalCGST +
            totalSGST -
            discount;

            // Update order totals
            var updatePayload = new
            {
                OrderID = OrderID,
                ItemAmount = itemAmount,

                HandlingFee = handlingFee,
                DeliveryFee = deliveryFee,

                CGST = totalCGST,
                SGST = totalSGST,

                Discount = discount,

                TotalAmount = totalAmount
            };

            // Call API to update order amounts
            await _apiService.PostAPI("UpdateOrderAmounts", updatePayload);

            TempData["NotificationStatus"] = "Products added and order amount updated successfully!";
            TempData["NotificationType"] = "success";

            return RedirectToPage(new { OrderID });
        }

        //   public async Task<IActionResult> OnPostGenerateInvoiceAsync(
        //[FromServices] RazorViewToStringRenderer renderer)
        //   {
        //       await GetOrdersDetails();

        //       // ❌ Order not delivered
        //       if (getOrderDetails.OrdersDetails.DeliveryStatus != "Order Delivered")
        //       {
        //           TempData["NotificationStatus"] = "Invoice can be generated only after the order is delivered.";
        //           TempData["NotificationType"] = "danger";
        //           return RedirectToPage(new { OrderID });
        //       }

        //       // ❌ Invoice ID not available
        //       if (getOrderDetails.InvoiceID <= 0)
        //       {
        //           TempData["NotificationStatus"] = "Invoice is not available for this order yet.";
        //           TempData["NotificationType"] = "warning";
        //           return RedirectToPage(new { OrderID });
        //       }

        //       // ✅ Generate invoice (no toast, direct download)
        //       var html = await renderer.RenderViewToStringAsync(
        //           "/Pages/Invoice.cshtml", getOrderDetails);

        //       using var playwright = await Playwright.CreateAsync();
        //       await using var browser = await playwright.Chromium.LaunchAsync(
        //           new BrowserTypeLaunchOptions
        //           {
        //               Headless = true,
        //               Args = new[]
        //               {
        //           "--no-sandbox",
        //           "--disable-setuid-sandbox",
        //           "--disable-dev-shm-usage"
        //               }
        //           });

        //       var page = await browser.NewPageAsync();
        //       await page.SetContentAsync(html, new PageSetContentOptions
        //       {
        //           WaitUntil = WaitUntilState.NetworkIdle
        //       });

        //       var pdf = await page.PdfAsync(new PagePdfOptions
        //       {
        //           Format = "A4",
        //           PrintBackground = true
        //       });

        //       return File(pdf, "application/pdf", $"Invoice_{OrderID}.pdf");
        //   }

        public async Task<IActionResult> OnPostGenerateInvoiceAsync()
        {
            await GetOrdersDetails();

            // ❌ Order not delivered
            if (getOrderDetails.OrdersDetails.DeliveryStatus != "Order Delivered")
            {
                TempData["NotificationStatus"] = "Invoice can be generated only after the order is delivered.";
                TempData["NotificationType"] = "danger";
                return RedirectToPage(new { OrderID });
            }

            // ❌ Invoice ID not available
            if (getOrderDetails.InvoiceID <= 0)
            {
                TempData["NotificationStatus"] = "Invoice is not available for this order yet.";
                TempData["NotificationType"] = "warning";
                return RedirectToPage(new { OrderID });
            }

            // ✅ Generate PDF using QuestPDF
            QuestPDF.Settings.License = LicenseType.Community;

            var document = new InvoiceDocument(getOrderDetails);
            var pdfBytes = document.GeneratePdf();

            return File(pdfBytes, "application/pdf", $"Invoice_{OrderID}.pdf");
        }

    }
}
