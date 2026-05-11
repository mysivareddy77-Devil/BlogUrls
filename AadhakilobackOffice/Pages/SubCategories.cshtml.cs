using AadhakiloBackOffice.Models;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace AadhakiloBackOffice.Pages
{
    [Authorize(Roles = "Admin,Agent")]
    public class SubCategoriesModel : PageModel
    {
        private readonly APIService _apiService;
        public List<SubCategories> SubCategoriesList { get; set; } = new List<SubCategories>();

        public SubCategoriesModel(APIService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadSubCategories();

            return Page();          
        }

        private async Task LoadSubCategories()
        {
            try
            {
                string responseContent = await _apiService.GetAPI("GetSubCategories");
                SubCategoriesList = JsonSerializer.Deserialize<List<SubCategories>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            try
            {
                var form = Request.Form;

                var subCategory = new SubCategories
                {
                    CategoryID = int.Parse(form["CategoryID"]),
                    SubCategory = form["SubCategoryName"],
                    ImageURL = form["ImageURL"],
                    Price = decimal.TryParse(form["Price"], out var price) ? price : 0,
                    Quantity = int.TryParse(form["Quantity"], out var qty) ? qty : 0,
                    Units = form["Units"],
                    Priority = int.TryParse(form["Priority"], out var prio) ? prio : 0,
                    Stock = int.TryParse(form["Stock"], out var stock) ? stock : 0,
                    MaxItem = int.TryParse(form["MaxItem"], out var maxItem) ? maxItem : 0,
                    HSNCode = form["HSNCode"],
                    GSTPercentage = decimal.TryParse(form["GSTPercentage"], out var gst) ? gst : 0,
                    isAvailable = form["isAvailable"] == "true"
                };

                string agentName = User.Identity?.Name ?? "Unknown";

                SubCategoriesRequest subcategoryRequest = new SubCategoriesRequest();
                subcategoryRequest.agentName = agentName;
                subcategoryRequest.subCategories = subCategory;

                string responseContent = await _apiService.PostAPI("AddSubCategories", subcategoryRequest);
            }
            catch (Exception ex)
            {
                // Handle/log error if needed
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEdit()
        {
            var id = int.Parse(Request.Form["id"]);
            ViewData["EditId"] = id;

            await LoadSubCategories(); // Load all again with edit row set
            return Page();
        }

        public async Task<IActionResult> OnPostUpdate()
        {
            var sub = new SubCategories
            {
                id = long.Parse(Request.Form["id"]),
                CategoryID = int.Parse(Request.Form["CategoryID"]),
                SubCategory = Request.Form["SubCategory"],
                ImageURL = Request.Form["ImageURL"],
                Price = decimal.Parse(Request.Form["Price"]),
                Quantity = int.Parse(Request.Form["Quantity"]),
                Units = Request.Form["Units"],
                Priority = int.Parse(Request.Form["Priority"]),
                Stock = int.Parse(Request.Form["Stock"]),
                MaxItem = int.Parse(Request.Form["MaxItem"]),
                HSNCode = Request.Form["HSNCode"],
                GSTPercentage = decimal.Parse(Request.Form["GSTPercentage"]),
                isAvailable = Request.Form["isAvailable"] == "true"
            };

            string agentName = User.Identity?.Name ?? "Unknown";

            SubCategoriesRequest subcategoryRequest = new SubCategoriesRequest();
            subcategoryRequest.agentName = agentName;
            subcategoryRequest.subCategories = sub;

            await _apiService.PostAPI("UpdateSubCategories", subcategoryRequest); // Replace with your actual update method
            await LoadSubCategories();
            return Page();
        }


    }
}
