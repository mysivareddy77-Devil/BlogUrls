using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AadhakilobackOffice.Models;
using AadhakiloBackOffice.Models;
using AadhakiloBackOffice.Services;
using System.Text.Json;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;

namespace AadhakilobackOffice.Pages
{

    [Authorize(Roles = "Admin,Agent")]
    public class AddBookingModel : PageModel
    {
        [BindProperty]
        public Booking Booking { get; set; } = new();

        [BindProperty]
        [Required(ErrorMessage = "At least one product must be added")]
        [MinLength(1, ErrorMessage = "At least one product must be added")]
        public List<BookingProduct> BookingProducts { get; set; } = new List<BookingProduct>
        {
            new BookingProduct() // start with one empty product row
        };

        public List<DistinctSubCategories> distinctSubCategoriesList { get; set; } = new();

        private readonly APIService _apiService;

        public AddBookingModel(APIService apiService)
        {
            _apiService = apiService;
        }

        public async Task OnGet()
        {
            await GetItems();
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
            if (!ModelState.IsValid)
            {
                await GetItems(); // <-- reload dropdowns if validation fails
                return Page();
            }

            await GetItems();
            decimal Total = 0;
            foreach (var product in BookingProducts)
            {
                var sub = distinctSubCategoriesList
                    .FirstOrDefault(s => s.SubCategory.Equals(product.SubCategory, StringComparison.OrdinalIgnoreCase));

                if (sub != null)
                {
                    product.ImageURL = "https://aadhakilo.blob.core.windows.net/images/" + sub.ImageURL.ToLower() + ".png"; // Auto-bind image URL
                }
                product.TotalPrice = product.Units * product.Price;
                Total += product.TotalPrice;
            }

            Booking.TotalAmount = Total + Booking.HandlingFee + Booking.DeliveryFee + Booking.CGST + Booking.SGST - Booking.Discount;

            var request = new AddBookingRequest
            {
                Booking = Booking,
                BookingProducts = BookingProducts
            };

            var json = JsonSerializer.Serialize(request, new JsonSerializerOptions { WriteIndented = true });


            // TODO: Call your repository/service to save booking + products
            // Call your API to save
            var status = await _apiService.PostAPI("AddBooking", request);

            TempData["Success"] = "Booking added successfully!";
            await GetItems(); // <-- reload dropdowns if validation fails
            return Page();
        }     
    }
}
