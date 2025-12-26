using AadhakiloBackOffice.Models;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace AadhakiloBackOffice.Pages
{
    [Authorize(Roles = "Admin,Agent")]
    public class WhatsappInboxModel : PageModel
    {
        public List<WhatsappInboxMessage> whatsappInboxMessages { get; set; } = new();

        private readonly APIService _apiService;

        public WhatsappInboxModel(APIService apiService)
        {
            _apiService = apiService;
        }

        // Initial page load
        public async Task<IActionResult> OnGetAsync()
        {
            await LoadWhatsAppInbox();  //LoadWhatsAppInbox

            return Page();
        }

        private async Task LoadWhatsAppInbox()
        {
            var responseContent = await _apiService.GetAPI($"GetWhatsappInboxMessage");
            whatsappInboxMessages = JsonSerializer.Deserialize<List<WhatsappInboxMessage>>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
    }
}
