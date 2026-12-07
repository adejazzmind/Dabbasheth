using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dabbasheth.Data;
using Dabbasheth.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dabbasheth.Controllers
{
    [Route("Admin/JoinRequests")]
    public class AjoRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AjoRequestsController(ApplicationDbContext context) => _context = context;

        private bool IsAdmin() =>
            HttpContext.Session.GetString("UserRole") == "Admin" ||
            TempData.Peek("UserRole")?.ToString() == "Admin";

        private string AdminEmail() =>
            HttpContext.Session.GetString("UserEmail") ?? TempData.Peek("UserEmail")?.ToString() ?? "admin";

        private IActionResult Fail(string msg)
        {
            TempData["Error"] = msg;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var requests = await _context.AjoJoinRequests.AsNoTracking()
                .OrderByDescending(r => r.RequestedAt).Take(200).ToListAsync();
            var groupIds = requests.Select(r => r.ThriftGroupId).Distinct().ToList();
            var groups = (await _context.ThriftGroups.AsNoTracking().Include(g => g.MemberPlans)
                .Where(g => groupIds.Contains(g.Id)).ToListAsync()).ToDictionary(g => g.Id);
            var emailList = requests.Select(r => r.UserEmail.ToLower()).Distinct().ToList();
            var userRows = await _context.Users.AsNoTracking()
                .Where(u => emailList.Contains(u.Email.ToLower()))
                .Select(u => new { Email = u.Email.ToLower(), u.FullName }).ToListAsync();
            var names = new Dictionary<string, string>();
            foreach (var u in userRows) names.TryAdd(u.Email, u.FullName);

            var rows = new List<JoinRequestRow>();
            foreach (var r in requests)
            {
                groups.TryGetValue(r.ThriftGroupId, out var g);
                var taken = g?.MemberPlans?.Select(p => p.PayoutOrder).ToHashSet() ?? new HashSet<int>();
                var next = 1;
                while (taken.Contains(next)) next++;
                names.TryGetValue(r.UserEmail.ToLower(), out var nm);
                rows.Add(new JoinRequestRow
                {
                    Id = r.Id, GroupId = r.ThriftGroupId,
                    GroupName = g?.GroupName ?? "(deleted group)",
                    GroupAmount = g?.CategoryAmount ?? 0m,
                    Members = g?.MemberPlans?.Count ?? 0,
                    Capacity = g?.TotalMembers ?? 0,
                    Email = r.UserEmail, FullName = nm ?? r.UserEmail,
                    RequestedAt = r.RequestedAt, Status = r.Status,
                    DecidedAt = r.DecidedAt, DecisionNote = r.DecisionNote,
                    AssignedPayoutOrder = r.AssignedPayoutOrder, NextFreeSlot = next
                });
            }

            return View(new JoinRequestsViewModel
            {
                Pending = rows.Where(x => x.Status == "Pending Review").OrderBy(x => x.RequestedAt).ToList(),
                Decided = rows.Where(x => x.Status != "Pending Review").Take(30).ToList()
            });
        }

        [HttpPost("Approve")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id, int payoutOrder)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var req = await _context.AjoJoinRequests.FirstOrDefaultAsync(r => r.Id == id);
            if (req == null || req.Status != "Pending Review") return Fail("Request not found or already decided.");

            var group = await _context.ThriftGroups.Include(g => g.MemberPlans).FirstOrDefaultAsync(g => g.Id == req.ThriftGroupId);
            if (group == null || group.GroupType != "Ajo" || group.Status != "Active") return Fail("This group is not an active Ajo group.");
            if (payoutOrder < 1) return Fail("Enter a payout slot of 1 or higher.");

            var plans = group.MemberPlans ?? new List<ThriftPlan>();
            if (group.TotalMembers > 0 && plans.Count >= group.TotalMembers) return Fail("This group is already full.");
            if (plans.Any(p => p.PayoutOrder == payoutOrder)) return Fail($"Payout slot {payoutOrder} is already taken.");
            if (plans.Any(p => string.Equals(p.UserEmail, req.UserEmail, StringComparison.OrdinalIgnoreCase))) return Fail("This member is already in the group.");

            _context.ThriftPlans.Add(new ThriftPlan
            {
                ThriftGroupId = group.Id,
                UserEmail = req.UserEmail,
                PayoutOrder = payoutOrder,
                Title = "Ajo Slot",
                Status = "Active",
                StartDate = DateTime.UtcNow,
                MaturityDate = DateTime.UtcNow.AddMonths(Math.Max(group.DurationMonths, 1)),
                Frequency = "Monthly"
            });
            req.Status = "Approved";
            req.DecidedAt = DateTime.UtcNow;
            req.DecidedBy = AdminEmail();
            req.AssignedPayoutOrder = payoutOrder;
            await _context.SaveChangesAsync();

            TempData["Message"] = $"{req.UserEmail} approved for {group.GroupName} (slot {payoutOrder}).";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("Reject")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string? note)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var req = await _context.AjoJoinRequests.FirstOrDefaultAsync(r => r.Id == id);
            if (req == null || req.Status != "Pending Review") return Fail("Request not found or already decided.");

            req.Status = "Rejected";
            req.DecidedAt = DateTime.UtcNow;
            req.DecidedBy = AdminEmail();
            req.DecisionNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Request from {req.UserEmail} rejected.";
            return RedirectToAction(nameof(Index));
        }
    }
}