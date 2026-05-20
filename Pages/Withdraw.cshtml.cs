using CashNet.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CashNet.Pages;

public class WithdrawModel : PageModel
{
    private readonly CashNetDbContext _context;

    [BindProperty]
    public decimal Amount { get; set; }

    public decimal CurrentBalance { get; set; }
    public decimal NewBalance { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public string SuccessMessage { get; set; } = string.Empty;

    public WithdrawModel(CashNetDbContext context)
    {
        _context = context;
    }

    public void OnGet()
    {
        // Check if user is logged in
        var userId = HttpContext.Session.GetInt32("UserId");
        
        if (!userId.HasValue)
        {
            HttpContext.Response.Redirect("/Login");
            return;
        }

        // Get current balance
        var user = _context.Users.FirstOrDefault(u => u.Id == userId);
        if (user != null)
        {
            CurrentBalance = user.Balance;
        }
    }

    public IActionResult OnPost()
    {
        // Check if user is logged in
        var userId = HttpContext.Session.GetInt32("UserId");
        
        if (!userId.HasValue)
        {
            return RedirectToPage("/Login");
        }

        var user = _context.Users.FirstOrDefault(u => u.Id == userId);
        if (user == null)
        {
            ErrorMessage = "User not found";
            OnGet();
            return Page();
        }

        CurrentBalance = user.Balance;

        // Validate amount
        if (Amount <= 0)
        {
            ErrorMessage = "Withdrawal amount must be greater than $0.00";
            return Page();
        }

        // Check if sufficient balance
        if (Amount > user.Balance)
        {
            ErrorMessage = $"Insufficient balance. You can withdraw up to {user.Balance:C2}";
            return Page();
        }

        // Update balance
        user.Balance -= Amount;
        _context.Users.Update(user);
        _context.SaveChanges();

        NewBalance = user.Balance;
        SuccessMessage = $"Successfully withdrew {Amount:C2}!";

        return Page();
    }
}
