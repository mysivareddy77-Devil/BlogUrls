using AadhakiloBackOffice.Models;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace AadhakilobackOffice.Pages
{
    [Authorize(Roles = "Admin,Agent")]
    public class CategoriesBulkModel : PageModel
    {

        public List<Categories> CategoriesList { get; set; } = new List<Categories>();
        [BindProperty]
        public int EditCategoryId { get; set; }

        [BindProperty]
        public Categories EditCategory { get; set; }
        private readonly APIService _apiService;

        public CategoriesBulkModel(APIService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadCategories();

            return Page();
        }

        private async Task LoadCategories()
        {
            try
            {
                string responseContent = await _apiService.GetAPI("Bulk/GetCategoriesBulk");
                CategoriesList = JsonSerializer.Deserialize<List<Categories>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
            }
        }

        public async Task<IActionResult> OnPostAdd()
        {
            try
            {
                var form = Request.Form;

                string category = form["Category"];
                string imageURL = form["ImageURL"];
                int priority = int.TryParse(form["Priority"], out int p) ? p : 0;
                bool isAvailable = form["isAvailable"] == "true";

                var newCategory = new Categories
                {
                    Category = category,
                    ImageURL = imageURL,
                    Priority = priority,
                    isAvailable = isAvailable
                };

                var status = await _apiService.PostAPI("Bulk/AddCategoriesBulk", newCategory);
            }
            catch (Exception ex)
            {
                // Optionally log: ex.Message
            }

            return RedirectToPage(); // Refresh to show updated list
        }


        public async Task<IActionResult> OnPostEdit(int editCategoryId)
        {
            ViewData["EditCategoryId"] = editCategoryId;
            await LoadCategories(); // Reload your list

            return Page();
        }


        public async Task<IActionResult> OnPostUpdate()
        {
            try
            {
                var form = Request.Form;

                int id = int.Parse(form["Id"]);
                string category = form["Category"];
                string imageURL = form["ImageURL"];
                int priority = int.TryParse(form["Priority"], out int p) ? p : 0;
                bool isAvailable = form["isAvailable"] == "true";

                var updatedCategory = new Categories
                {
                    id = id,
                    Category = category,
                    ImageURL = imageURL,
                    Priority = priority,
                    isAvailable = isAvailable
                };

                var status = await _apiService.PostAPI("Bulk/UpdateCategoriesBulk", updatedCategory);

                await LoadCategories();
            }
            catch (Exception ex)
            {
                // Optionally log ex.Message
            }

            return RedirectToPage();
        }
    }
}
