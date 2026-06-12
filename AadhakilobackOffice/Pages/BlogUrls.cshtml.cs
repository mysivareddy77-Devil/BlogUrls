using AadhakiloBackOffice.Models;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace AadhakiloBackOffice.Pages
{
    [Authorize(Roles = "Admin,Agent")]
    public class BlogUrlsModel : PageModel
    {
        private readonly APIService _apiService;
    
        public List<BlogUrls> BlogUrlsList { get; set; } = new();

        [BindProperty]
        public BlogUrls NewBlog { get; set; } = new();

        [BindProperty]
        public BlogUrls EditBlog { get; set; } = new();

        public int EditId { get; set; } = -1;

        [TempData]
public string SuccessMessage { get; set; }

[TempData]
public string ErrorMessage { get; set; }

        public BlogUrlsModel(APIService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadData();
            return Page();
        }

        private async Task LoadData()
        {
            var response = await _apiService.GetAPI("GetBlogUrls");

            

            BlogUrlsList = JsonSerializer.Deserialize<List<BlogUrls>>(response,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
        }

        // public async Task<IActionResult> OnPostAddAsync()
        // {
        //     string agent = User.Identity?.Name ?? "Unknown";

        //     var req = new
        //     {
        //         subCategoryID = NewBlog.subCategoryID,
        //         blogName = NewBlog.blogName,
        //         blogUrl = NewBlog.blogUrl,
        //         agentName = agent
        //     };

        //     await _apiService.PostAPI("AddBlogUrl", req);

        //     return RedirectToPage();
        // }

        public async Task<IActionResult> OnPostAddAsync()
{
    await LoadData();

    // bool exists = BlogUrlsList.Any(x =>
    //     x.blogName.Trim().ToLower() == NewBlog.blogName.Trim().ToLower());
    bool exists = BlogUrlsList.Any(x =>
    string.Equals(
        x.blogName?.Trim(),
        NewBlog.blogName?.Trim(),
        StringComparison.OrdinalIgnoreCase)
    ||
    string.Equals(
        x.blogUrl?.Trim(),
        NewBlog.blogUrl?.Trim(),
        StringComparison.OrdinalIgnoreCase));

    if (exists)
    {
        ErrorMessage = "❌ Blog URL already exists.";
        return RedirectToPage();
    }

    string agent = User.Identity?.Name ?? "Unknown";

    var req = new
    {
        subCategoryID = NewBlog.subCategoryID,
        blogName = NewBlog.blogName,
        blogUrl = NewBlog.blogUrl,
        agentName = agent
    };

    await _apiService.PostAPI("AddBlogUrl", req);

    SuccessMessage = "✅ Blog URL created successfully.";

    return RedirectToPage();
}
public async Task<IActionResult> OnPostEdit(int id)
{
    EditId = id;
    ViewData["EditId"] = id;

    await LoadData();

    return Page();
}

        // public async Task<IActionResult> OnPostUpdate()
        // {
        //     string agent = User.Identity?.Name ?? "Unknown";

        //     var req = new
        //     {
        //         id = EditBlog.Id,
        //         subCategoryID = EditBlog.subCategoryID,
        //         blogName = EditBlog.blogName,
        //         blogUrl = EditBlog.blogUrl,
        //         agentName = agent
        //     };

        //     await _apiService.PostAPI("UpdateBlogUrl", req);

        //     return RedirectToPage();
        // }

        public async Task<IActionResult> OnPostUpdate()
{
    string agent = User.Identity?.Name ?? "Unknown";

    var req = new
    {
        id = EditBlog.Id,
        subCategoryID = EditBlog.subCategoryID,
        blogName = EditBlog.blogName,
        blogUrl = EditBlog.blogUrl,
        agentName = agent
    };

    await _apiService.PostAPI("UpdateBlogUrl", req);

    SuccessMessage = "✅ Blog URL updated successfully.";

    return RedirectToPage();
}
    }
}