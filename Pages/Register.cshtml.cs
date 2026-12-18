
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PicktoLocalPickup.Data;
using PicktoLocalPickup.Models;

namespace PicktoLocalPickup.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public RegisterModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string FullName { get; set; } = string.Empty;

        [BindProperty]
        public string MobileNumber { get; set; } = string.Empty;

        [BindProperty]
        public string Pin { get; set; } = string.Empty;

        [BindProperty]
        public string ConfirmPin { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            FullName = FullName.Trim();
            MobileNumber = MobileNumber.Trim();

            if (string.IsNullOrWhiteSpace(FullName) || FullName.Length > 100)
            {
                ModelState.AddModelError(nameof(FullName),
                    "Please enter a name (maximum 100 characters).");
            }

            if (!Regex.IsMatch(MobileNumber, @"^[6-9]\d{9}$"))
            {
                ModelState.AddModelError(nameof(MobileNumber),
                    "Enter a valid 10-digit Indian mobile number.");
            }

            if (!Regex.IsMatch(Pin, @"^\d{4}$"))
            {
                ModelState.AddModelError(nameof(Pin),
                    "PIN must contain exactly 4 digits.");
            }

            if (Pin != ConfirmPin)
            {
                ModelState.AddModelError(nameof(ConfirmPin),
                    "PIN and Confirm PIN do not match.");
            }

            if (!ModelState.IsValid)
                return Page();

            bool mobileExists = await _context.Users
                .AnyAsync(u => u.MobileNumber == MobileNumber);

            if (mobileExists)
            {
                ModelState.AddModelError(nameof(MobileNumber),
                    "This mobile number is already registered.");
                return Page();
            }

            var user = new User
            {
                FullName = FullName,
                MobileNumber = MobileNumber,
                CreatedAt = DateTime.UtcNow
            };

            user.PinHash = _passwordHasher.HashPassword(user, Pin);

            _context.Users.Add(user);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(nameof(MobileNumber),
                    "This mobile number may already be registered. Please try another.");
                return Page();
            }

            Message = "Registration successful! You can now login.";

            FullName = string.Empty;
            MobileNumber = string.Empty;
            Pin = string.Empty;
            ConfirmPin = string.Empty;

            ModelState.Clear();

            return Page();
        }
    }
}
