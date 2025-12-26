using AadhakilobackOffice.Models;
using AadhakiloBackOffice.Models;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Text.Json;

namespace AadhakilobackOffice.Pages
{
    [Authorize(Roles = "Admin,Agent")]
    public class PartnerPerformanceModel : PageModel
    {
        [BindProperty]
        public DateTime FromDate { get; set; }

        [BindProperty]
        public DateTime ToDate { get; set; }

        public bool Submitted { get; set; } = false;

        public List<PartnerDeliverySummary> partnerDeliverySummaries { get; set; } = new();
        public string Message { get; set; } = string.Empty;


        private readonly APIService _apiService;

        public PartnerPerformanceModel(APIService apiService)
        {
            _apiService = apiService;
        }
        public async Task<IActionResult> OnGet()
        {
            // Default FromDate = Today at 00:00:00
            FromDate = DateTime.Today;

            // Default ToDate = Today at 23:59:59
            ToDate = DateTime.Today.AddDays(1).AddSeconds(-1);

            partnerDeliverySummaries = await GetPartnerPerformace(FromDate, ToDate);

            if (partnerDeliverySummaries.Count == 0)
            {
                Message = "No data available for the selected date range.";
            }

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            // Ensure ToDate always has time as 23:59:59
            ToDate = ToDate.Date.AddDays(1).AddSeconds(-1);

            partnerDeliverySummaries = await GetPartnerPerformace(FromDate, ToDate);

            if (partnerDeliverySummaries.Count == 0)
            {
                Message = "No data available for the selected date range.";
            }

            return Page();
        }

        private async Task<List<PartnerDeliverySummary>> GetPartnerPerformace(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var data = new
                {
                    FromDate = fromDate,
                    ToDate = toDate
                };

                var responseContent = await _apiService.PostAPI("GetPartnerDeliverySummary", data);

                partnerDeliverySummaries = JsonSerializer.Deserialize<List<PartnerDeliverySummary>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<PartnerDeliverySummary>();
            }
            catch (Exception ex)
            {
                Message = "An error occurred while fetching data.";
            }

            return partnerDeliverySummaries;
        }
    }
}
