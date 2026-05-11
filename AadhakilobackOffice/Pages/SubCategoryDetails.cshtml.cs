using AadhakiloBackOffice.Models;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace AadhakiloBackOffice.Pages
{
    [Authorize(Roles = "Admin,Agent")]
    public class SubCategoryDetailsModel : PageModel
    {
        private readonly APIService _apiService;
        public List<SubCategoriesDetails> SubCategoriesDetailsList { get; set; } = new List<SubCategoriesDetails>();
        [BindProperty]
        public SubCategoriesDetails NewSubCategory { get; set; } = new();

        [BindProperty]
        public int EditId { get; set; } = -1;

        [BindProperty]
        public SubCategoriesDetails EditableSubCategory { get; set; } = new();

        public SubCategoryDetailsModel(APIService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            if (TempData.ContainsKey("ScrollToId"))
            {
                ViewData["ScrollToId"] = TempData["ScrollToId"];
            }

            if (TempData.ContainsKey("EditId"))
            {
                EditId = Convert.ToInt32(TempData["EditId"]);
            }

            await LoadSubCategoryDetails();

            EditableSubCategory = SubCategoriesDetailsList
                .FirstOrDefault(x => x.Id == EditId) ?? new();

            return Page();
        }
        private async Task LoadSubCategoryDetails()
        {
            try
            {
                string responseContent = await _apiService.GetAPI("GetSubCategoryDetails");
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
                string agentName = User.Identity?.Name ?? "Unknown";

                SubCategoriesDetailsRequest subCategoriesDetailsRequest = new SubCategoriesDetailsRequest();
                subCategoriesDetailsRequest.subCategoriesDetails = NewSubCategory;
                subCategoriesDetailsRequest.agentName = agentName;
                var response = await _apiService.PostAPI("AddSubCategoryDetails", subCategoriesDetailsRequest);

                await LoadSubCategoryDetails();
            }
            catch (Exception ex)
            {
                // Handle exception
            }

            return Page();
        }

        public IActionResult OnPostEdit(int id)
        {
            TempData["ScrollToId"] = id;
            TempData["EditId"] = id;

            return RedirectToPage();
        }


        public async Task<IActionResult> OnPostUpdate()
        {
            try
            {
                var scrollToId = ViewData["ScrollToId"]?.ToString();

                string agentName = User.Identity?.Name ?? "Unknown";

                SubCategoriesDetailsRequest subCategoriesDetailsRequest = new SubCategoriesDetailsRequest();
                subCategoriesDetailsRequest.subCategoriesDetails = EditableSubCategory;
                subCategoriesDetailsRequest.agentName = agentName;

                var response = await _apiService.PostAPI("UpdateSubCategoryDetails", subCategoriesDetailsRequest);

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
