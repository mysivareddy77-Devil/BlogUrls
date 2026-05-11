using AadhakilobackOffice.Models;
using AadhakiloBackOffice.Models;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace AadhakilobackOffice.Pages
{

    [Authorize(Roles = "Admin,Agent")]
    public class ProcurementModel : PageModel
    {
        [BindProperty]
        public Procurement Procurement { get; set; } = new();

        public List<Procurement> ProcurementList { get; set; } = new();
        public List<DistinctSubCategories> distinctSubCategoriesList { get; set; } = new();

        private readonly APIService _apiService;

        public ProcurementModel(APIService apiService)
        {
            _apiService = apiService;
        }

        public async Task OnGet()
        {
            if (Procurement == null)
                Procurement = new Procurement();

            if (Procurement.ProcurementDateTime == default)
                Procurement.ProcurementDateTime = DateTime.UtcNow.ToIST();

            await GetItems();
            await GetProcurement();
        }

        public async Task GetItems()
        {
            try
            {
                string responseContent = await _apiService.GetAPI("GetDistinctItems");

                distinctSubCategoriesList = JsonSerializer.Deserialize<List<DistinctSubCategories>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch
            {
                distinctSubCategoriesList = new List<DistinctSubCategories>();
            }
        } 

        public async Task<IActionResult> OnPost()
        {
            try
            {

                if (!ModelState.IsValid)
                {
                    // Reload procurement list so table doesn’t break
                    await GetProcurement();
                    return Page(); // return same page with validation errors
                }

                var form = Request.Form;

                string itemName = form["Procurement.ItemName"];
                string unit = form["Procurement.Unit"];
                decimal quantity = decimal.TryParse(form["Procurement.Quantity"], out decimal q) ? q : 0;
                decimal amount = decimal.TryParse(form["Procurement.Amount"], out decimal a) ? a : 0;
                string vendorName = form["Procurement.VendorName"];
                string paymentType = form["Procurement.PaymentType"];
                string procuredBy = form["Procurement.ProcuredBy"];
                string productType = form["Procurement.ProductType"];
                string updatedBy = form["Procurement.UpdatedBy"];
                string remarks = form["Procurement.Remarks"];

                // DateTime handling with fallback
                DateTime procurementDateTime = DateTime.Now;
                if (DateTime.TryParse(form["Procurement.ProcurementDateTime"], out DateTime dt))
                {
                    procurementDateTime = dt;
                }

                var newProcurement = new Procurement
                {
                    ItemName = itemName,
                    Unit = unit,
                    Quantity = quantity,
                    Amount = amount,
                    VendorName = vendorName,
                    PaymentType = paymentType,
                    ProcuredBy = procuredBy,
                    ProductType = productType,
                    UpdatedBy = User.Identity?.Name,
                    ProcurementDateTime = procurementDateTime,
                    Remarks = remarks
                };

                // Call your API to save
                var status = await _apiService.PostAPI("InsertProcurement", newProcurement);
            }
            catch (Exception ex)
            {
                // TODO: Log ex.Message
            }

            return RedirectToPage(); // Refresh after save
        }

        private async Task GetProcurement()
        {
            try
            {
                string responseContent = await _apiService.GetAPI("GetProcurement");

                ProcurementList = JsonSerializer.Deserialize<List<Procurement>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch
            {
                ProcurementList = new List<Procurement>();
            }
        }

        public async Task<IActionResult> OnPostUpdate()
        {
            var form = Request.Form;

            var procurement = new Procurement
            {
                id = Convert.ToInt32(form["id"]),
                ItemName = form["ItemName"],
                Quantity = decimal.Parse(form["Quantity"]),
                Unit = form["Unit"],
                Amount = decimal.Parse(form["Amount"]),
                VendorName = form["VendorName"],
                PaymentType = form["PaymentType"],
                ProcuredBy = form["ProcuredBy"],
                UpdatedBy = User.Identity?.Name,
                ProductType = form["ProductType"],
                Remarks = form["Remarks"],
                ProcurementDateTime = DateTime.Parse(form["ProcurementDateTime"])
            };

            await _apiService.PostAPI("UpdateProcurement", procurement);

            return new JsonResult(new { success = true });
        }

    }

    // Extension method
    public static class DateTimeExtensions
    {
        public static DateTime ToIST(this DateTime dt)
        {
            return TimeZoneInfo.ConvertTimeFromUtc(
                dt,
                TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")
            );
        }
    }


}
