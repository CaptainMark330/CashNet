using CashNet.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CashNet.Pages;

public class BalanceModel : PageModel
{
    private readonly CashNetDbContext _context;

    public string UserName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public decimal Balance { get; set; }

    public BalanceModel(CashNetDbContext context)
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

        UserName = HttpContext.Session.GetString("UserName") ?? string.Empty;
        AccountNumber = HttpContext.Session.GetString("AccountNumber") ?? string.Empty;

        // Get balance from database
        var user = _context.Users.FirstOrDefault(u => u.Id == userId);
        if (user != null)
        {
            Balance = user.Balance;
        }
    }
}
