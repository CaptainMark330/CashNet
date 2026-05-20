using CashNet.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CashNet.Pages
{
    public class TransferModel : PageModel
    {
        private readonly CashNetDbContext _context;

        public TransferModel(CashNetDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string? RecipientAccount { get; set; }

        [BindProperty]
        public decimal Amount { get; set; }

        public decimal CurrentBalance { get; set; }
        public decimal NewBalance { get; set; }

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public IActionResult OnGet()
        {
            // Check if user is logged in
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToPage("/Login");
            }

            // Get current user's balance
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user != null)
            {
                CurrentBalance = user.Balance;
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            // Check if user is logged in
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToPage("/Login");
            }

            // Get the current user (sender)
            var sender = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (sender == null)
            {
                ErrorMessage = "User not found.";
                return Page();
            }

            CurrentBalance = sender.Balance;

            // Validate input
            if (string.IsNullOrWhiteSpace(RecipientAccount))
            {
                ErrorMessage = "Recipient account number is required.";
                return Page();
            }

            if (Amount <= 0)
            {
                ErrorMessage = "Transfer amount must be greater than $0.00.";
                return Page();
            }

            // Check if sender has sufficient balance
            if (Amount > sender.Balance)
            {
                ErrorMessage = $"Insufficient balance. You can transfer up to {sender.Balance:C2}.";
                return Page();
            }

            // Find the recipient
            var recipient = _context.Users.FirstOrDefault(u => u.AccountNumber == RecipientAccount.Trim());
            if (recipient == null)
            {
                ErrorMessage = "Recipient account not found.";
                return Page();
            }

            // Check if trying to transfer to own account
            if (sender.Id == recipient.Id)
            {
                ErrorMessage = "You cannot transfer money to your own account.";
                return Page();
            }

            try
            {
                // Perform the transfer
                sender.Balance -= Amount;
                recipient.Balance += Amount;

                _context.Users.Update(sender);
                _context.Users.Update(recipient);
                _context.SaveChanges();

                NewBalance = sender.Balance;
                SuccessMessage = $"Successfully transferred {Amount:C2} to {recipient.Name} ({recipient.AccountNumber}).";
                
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error processing transfer: {ex.Message}";
                return Page();
            }
        }
    }
}
