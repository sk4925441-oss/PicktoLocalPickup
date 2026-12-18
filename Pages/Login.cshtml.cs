
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PicktoLocalPickup.Data;
using PicktoLocalPickup.Models;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace PicktoLocalPickup.Pages
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public LoginModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string MobileNumber { get; set; } = string.Empty;

        [BindProperty]
        public string Pin { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            MobileNumber = MobileNumber.Trim();

            if (!Regex.IsMatch(MobileNumber, @"^[6-9]\d{9}$") ||
                !Regex.IsMatch(Pin, @"^\d{4}$"))
            {
                Message = "Please enter a valid mobile number and 4-digit PIN.";
                return Page();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.MobileNumber == MobileNumber);

            if (user == null)
            {
                Message = "Invalid mobile number or PIN.";
                return Page();
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user, user.PinHash, Pin);

            if (result == PasswordVerificationResult.Failed)
            {
                Message = "Invalid mobile number or PIN.";
                return Page();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.MobilePhone, user.MobileNumber)
            };

            var identity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToPage("/Index");
        }
    }
}
