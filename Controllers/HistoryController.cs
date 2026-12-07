using System.Linq;
using System.Threading.Tasks;
using Dabbasheth.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dabbasheth.Controllers
{
    [Route("History")]
    public class HistoryController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HistoryController(ApplicationDbContext context) => _context = context;

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var email = HttpContext.Session.GetString("UserEmail") ?? TempData.Peek("UserEmail")?.ToString();
            if (string.IsNullOrEmpty(email)) return RedirectToAction("Login", "Account");
            var e = email.ToLower();
            var items = await _context.Transactions.AsNoTracking()
                .Where(t => t.UserEmail.ToLower() == e)
                .OrderByDescending(t => t.Date).Take(100).ToListAsync();
            return View(items);
        }
    }
}