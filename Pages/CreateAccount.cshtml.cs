using CashNet.Data;
using CashNet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CashNet.Pages
{
    public class CreateAccountModel : PageModel
    {
        private readonly CashNetDbContext _context;

        public CreateAccountModel(CashNetDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string? AccountNumber { get; set; }

        [BindProperty]
        public string? Name { get; set; }

        [BindProperty]
        public string? Pin { get; set; }

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public IActionResult OnPost()
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(AccountNumber) || 
                string.IsNullOrWhiteSpace(Name) || 
                string.IsNullOrWhiteSpace(Pin))
            {
                ErrorMessage = "All fields are required.";
                return Page();
            }

            // Validate PIN is 4 digits
            if (Pin.Length != 4 || !int.TryParse(Pin, out _))
            {
                ErrorMessage = "PIN must be exactly 4 digits.";
                return Page();
            }

            // Check if account already exists
            var existingAccount = _context.Users.FirstOrDefault(u => u.AccountNumber == AccountNumber);
            if (existingAccount != null)
            {
                ErrorMessage = "This account number is already taken. Please choose a different one.";
                return Page();
            }

            // Create new user
            var newUser = new User
            {
                AccountNumber = AccountNumber.Trim(),
                Name = Name.Trim(),
                Pin = Pin,
                Balance = 1000m // Starting balance of $1,000
            };

            try
            {
                _context.Users.Add(newUser);
                _context.SaveChanges();

                // Auto-login the new user
                HttpContext.Session.SetInt32("UserId", newUser.Id);
                HttpContext.Session.SetString("UserName", newUser.Name);
                HttpContext.Session.SetString("AccountNumber", newUser.AccountNumber);

                return RedirectToPage("/Dashboard");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error creating account: {ex.Message}";
                return Page();
            }
        }
    }
}
