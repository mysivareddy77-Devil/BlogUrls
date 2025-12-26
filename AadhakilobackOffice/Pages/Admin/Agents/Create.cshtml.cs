using System.ComponentModel.DataAnnotations;
using AadhakilobackOffice.data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AadhakilobackOffice.Pages.Admin.Agents
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public CreateModel(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required, EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required, MinLength(6)]
            public string Password { get; set; } = string.Empty;

            [Required, Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
            public string ConfirmPassword { get; set; } = string.Empty;

            public string? FullName { get; set; }
            [Phone] public string? PhoneNumber { get; set; }

            [Required]
            public string Role { get; set; } = "Agent"; // Default
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            // Ensure the selected role exists
            if (!await _roleManager.RoleExistsAsync(Input.Role))
            {
                var roleResult = await _roleManager.CreateAsync(new IdentityRole(Input.Role));
                if (!roleResult.Succeeded)
                {
                    foreach (var err in roleResult.Errors)
                        ModelState.AddModelError(string.Empty, err.Description);
                    return Page();
                }
            }

            // Check if user already exists
            var existing = await _userManager.FindByEmailAsync(Input.Email);
            if (existing != null)
            {
                if (!await _userManager.IsInRoleAsync(existing, Input.Role))
                {
                    var addRole = await _userManager.AddToRoleAsync(existing, Input.Role);
                    if (!addRole.Succeeded)
                    {
                        foreach (var err in addRole.Errors)
                            ModelState.AddModelError(string.Empty, err.Description);
                        return Page();
                    }
                }

                TempData["Success"] = $"User already existed. Ensured {Input.Role} role is assigned to {Input.Email}.";
                return RedirectToPage("./Create");
            }

            // Create new user
            var user = new ApplicationUser
            {
                UserName = Input.Email,
                Email = Input.Email,
                EmailConfirmed = true,
                PhoneNumber = Input.PhoneNumber
                // If ApplicationUser has FullName property, map it here
            };

            var createResult = await _userManager.CreateAsync(user, Input.Password);
            if (!createResult.Succeeded)
            {
                foreach (var err in createResult.Errors)
                    ModelState.AddModelError(string.Empty, err.Description);
                return Page();
            }

            // Assign role
            var roleAssign = await _userManager.AddToRoleAsync(user, Input.Role);
            if (!roleAssign.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                foreach (var err in roleAssign.Errors)
                    ModelState.AddModelError(string.Empty, err.Description);
                return Page();
            }

            TempData["Success"] = $"{Input.Role} user created: {Input.Email}";
            ModelState.Clear();
            Input = new(); // reset form
            return RedirectToPage("./Create");
        }
    }
}
