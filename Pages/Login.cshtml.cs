using CashNet.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CashNet.Pages;

public class LoginModel : PageModel
{
    private readonly CashNetDbContext _context;

    [BindProperty]
    public string AccountNumber { get; set; } = string.Empty;

    [BindProperty]
    public string Pin { get; set; } = string.Empty;

    public string ErrorMessage { get; set; } = string.Empty;

    public LoginModel(CashNetDbContext context)
    {
        _context = context;
    }

    public IActionResult OnPost()
    {
        if (string.IsNullOrEmpty(AccountNumber) || string.IsNullOrEmpty(Pin))
        {
            ErrorMessage = "Account number and PIN are required.";
            return Page();
        }

        var user = _context.Users.FirstOrDefault(u => u.AccountNumber == AccountNumber);

        if (user == null || user.Pin != Pin)
        {
            ErrorMessage = "Invalid account number or PIN.";
            return Page();
        }

        // Store user ID in session
        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.Name);
        HttpContext.Session.SetString("AccountNumber", user.AccountNumber);

        return RedirectToPage("/Dashboard");
    }
}
