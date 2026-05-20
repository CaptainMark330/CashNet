using CashNet.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CashNet.Pages;

public class DepositModel : PageModel
{
    private readonly CashNetDbContext _context;

    [BindProperty]
    public decimal Amount { get; set; }

    public decimal CurrentBalance { get; set; }
    public decimal NewBalance { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public string SuccessMessage { get; set; } = string.Empty;

    public DepositModel(CashNetDbContext context)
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

        // Validate amount
        if (Amount <= 0)
        {
            ErrorMessage = "Deposit amount must be greater than $0.00";
            OnGet();
            return Page();
        }

        var user = _context.Users.FirstOrDefault(u => u.Id == userId);
        if (user == null)
        {
            ErrorMessage = "User not found";
            return Page();
        }

        // Update balance
        user.Balance += Amount;
        _context.Users.Update(user);
        _context.SaveChanges();

        CurrentBalance = user.Balance - Amount;
        NewBalance = user.Balance;
        SuccessMessage = $"Successfully deposited {Amount:C2}!";

        return Page();
    }
}
