using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AadhakilobackOffice.Models;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;

namespace AadhakilobackOffice.Pages
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [IgnoreAntiforgeryToken]
    [Authorize(Roles = "Admin,Agent")]
    public class ErrorModel : PageModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

        public ErrorLog ErrorDetails { get; set; }  // Bind your custom model

        private readonly ILogger<ErrorModel> _logger;
        private readonly APIService _apiService;
        public ErrorModel(ILogger<ErrorModel> logger, APIService apiService)
        {
            _logger = logger;
            _apiService = apiService;

        }


        public async Task OnGet()
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;

            // Get the exception details
            var exceptionHandlerPathFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            if (exceptionHandlerPathFeature != null && exceptionHandlerPathFeature.Error != null)
            {
                var ex = exceptionHandlerPathFeature.Error;

                ErrorDetails = new ErrorLog
                {
                    Source = ex.Source ?? "Unknown",
                    Message = ex.Message ?? "",
                    StackTrace = ex.StackTrace ?? string.Empty
                };

                await _apiService.PostAPI("InsertErrorLog", ErrorDetails);
            }
        }
    }
}
