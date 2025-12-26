using AadhakiloBackOffice.Models;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace AadhakilobackOffice.Pages
{
    [Authorize(Roles = "Admin,Agent")]

    public class SubCategoryDetailsBulkModel : PageModel
    {

        private readonly APIService _apiService;
        public List<SubCategoriesDetails> SubCategoriesDetailsList { get; set; } = new List<SubCategoriesDetails>();
        [BindProperty]
        public SubCategoriesDetails NewSubCategory { get; set; } = new();

        [BindProperty]
        public int EditId { get; set; } = -1;

        [BindProperty]
        public SubCategoriesDetails EditableSubCategory { get; set; } = new();

        public SubCategoryDetailsBulkModel(APIService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> OnGetAsync()
        {

            if (TempData.ContainsKey("ScrollToId"))
            {
                ViewData["ScrollToId"] = TempData["ScrollToId"];
            }

            await LoadSubCategoryDetails();

            return Page();
        }

        private async Task LoadSubCategoryDetails()
        {
            try
            {
                string responseContent = await _apiService.GetAPI("Bulk/GetSubCategoryDetailsBulk");
                SubCategoriesDetailsList = JsonSerializer.Deserialize<List<SubCategoriesDetails>>(responseContent, new JsonSerializerOptions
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
                var response = await _apiService.PostAPI("Bulk/AddSubCategoryDetailsBulk", NewSubCategory);

                await LoadSubCategoryDetails();
            }
            catch (Exception ex)
            {
                // Handle exception
            }

            return Page();
        }

        public async Task<IActionResult> OnPostEdit(int id)
        {
            var scrollToId = ViewData["ScrollToId"]?.ToString();

            await LoadSubCategoryDetails(); // <-- You must reload the list
            EditId = id;

            // Optional: pre-fill the EditableSubCategory
            EditableSubCategory = SubCategoriesDetailsList.FirstOrDefault(x => x.Id == id) ?? new();

            return Page();
        }


        public async Task<IActionResult> OnPostUpdate()
        {
            try
            {
                var scrollToId = ViewData["ScrollToId"]?.ToString();

                var response = await _apiService.PostAPI("Bulk/UpdateSubCategoryDetailsBulk", EditableSubCategory);

                // After update, reload list
                await LoadSubCategoryDetails();
                EditId = -1; // exit edit mode
            }
            catch (Exception ex)
            {
                // Handle exception
            }

            return RedirectToPage(); // refresh page and scroll
        }

    }
}
