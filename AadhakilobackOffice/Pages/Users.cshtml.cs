using AadhakiloBackOffice.Models;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace AadhakiloBackOffice.Pages
{
    [Authorize(Roles = "Admin")]
    public class UsersModel : PageModel
    {
        private readonly APIService _apiService;
        public List<Users> usersList { get; set; } = new List<Users>();

        public UsersModel(APIService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadUsers();

            return Page();
        }

        private async Task LoadUsers()
        {
            try
            {
                string responseContent = await _apiService.GetAPI("GetUsers");
                usersList = JsonSerializer.Deserialize<List<Users>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {

            }
        }
    }
}
