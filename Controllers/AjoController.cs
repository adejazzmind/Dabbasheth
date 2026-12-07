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
    [Route("Ajo")]
    public class AjoController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AjoController(ApplicationDbContext context) => _context = context;

        private string? MemberEmail() =>
            HttpContext.Session.GetString("UserEmail") ?? TempData.Peek("UserEmail")?.ToString();

        private IActionResult Back(string? msg = null, string? err = null)
        {
            if (msg != null) TempData["Message"] = msg;
            if (err != null) TempData["Error"] = err;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var email = MemberEmail();
            if (string.IsNullOrEmpty(email)) return RedirectToAction("Login", "Account");
            var e = email.ToLower();

            var groups = await _context.ThriftGroups.AsNoTracking().Include(g => g.MemberPlans)
                .Where(g => g.GroupType == "Ajo" && g.Status == "Active")
                .OrderBy(g => g.GroupName).ToListAsync();

            var reqs = await _context.AjoJoinRequests.AsNoTracking()
                .Where(r => r.UserEmail.ToLower() == e)
                .OrderByDescending(r => r.RequestedAt).Take(30).ToListAsync();

            var reqGroupIds = reqs.Select(r => r.ThriftGroupId).Distinct().ToList();
            var nameRows = await _context.ThriftGroups.AsNoTracking()
                .Where(g => reqGroupIds.Contains(g.Id))
                .Select(g => new { g.Id, g.GroupName }).ToListAsync();
            var names = nameRows.ToDictionary(x => x.Id, x => x.GroupName);

            var pendingGroupIds = reqs.Where(r => r.Status == "Pending Review").Select(r => r.ThriftGroupId).ToHashSet();

            var vm = new AjoBrowseViewModel();
            foreach (var g in groups)
            {
                var plans = g.MemberPlans ?? new List<ThriftPlan>();
                var mine = plans.FirstOrDefault(p => (p.UserEmail ?? "").ToLower() == e);
                var full = g.TotalMembers > 0 && plans.Count >= g.TotalMembers;
                var state = mine != null ? "Joined" : pendingGroupIds.Contains(g.Id) ? "Pending" : full ? "Full" : "Open";
                vm.Groups.Add(new AjoGroupCard
                {
                    Id = g.Id, Name = g.GroupName, Amount = g.CategoryAmount,
                    DurationMonths = g.DurationMonths, Members = plans.Count,
                    Capacity = g.TotalMembers, State = state
                });
                if (mine != null)
                {
                    vm.MyGroups.Add(new AjoMyGroup
                    {
                        Name = g.GroupName, Amount = g.CategoryAmount, PayoutOrder = mine.PayoutOrder,
                        HasCollected = mine.HasCollected, Members = plans.Count, Capacity = g.TotalMembers
                    });
                }
            }
            foreach (var r in reqs)
            {
                names.TryGetValue(r.ThriftGroupId, out var gn);
                vm.Requests.Add(new AjoMyRequest
                {
                    Id = r.Id, GroupName = gn ?? "(group removed)", Status = r.Status,
                    RequestedAt = r.RequestedAt, DecidedAt = r.DecidedAt,
                    DecisionNote = r.DecisionNote, AssignedPayoutOrder = r.AssignedPayoutOrder
                });
            }
            return View(vm);
        }

        [HttpPost("RequestJoin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestJoin(int groupId)
        {
            var email = MemberEmail();
            if (string.IsNullOrEmpty(email)) return RedirectToAction("Login", "Account");
            var e = email.ToLower();

            var g = await _context.ThriftGroups.Include(x => x.MemberPlans).FirstOrDefaultAsync(x => x.Id == groupId);
            if (g == null || g.GroupType != "Ajo" || g.Status != "Active") return Back(err: "That group is not open for requests.");

            var plans = g.MemberPlans ?? new List<ThriftPlan>();
            if (plans.Any(p => (p.UserEmail ?? "").ToLower() == e)) return Back(err: "You are already a member of this group.");
            if (g.TotalMembers > 0 && plans.Count >= g.TotalMembers) return Back(err: "This group is already full.");

            var hasPending = await _context.AjoJoinRequests.AnyAsync(r =>
                r.ThriftGroupId == groupId && r.UserEmail.ToLower() == e && r.Status == "Pending Review");
            if (hasPending) return Back(err: "You already have a pending request for this group.");

            _context.AjoJoinRequests.Add(new AjoJoinRequest
            {
                ThriftGroupId = groupId, UserEmail = email, Status = "Pending Review", RequestedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            return Back(msg: $"Request sent for {g.GroupName}. An admin will review it and assign your payout slot.");
        }

        [HttpPost("Cancel")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var email = MemberEmail();
            if (string.IsNullOrEmpty(email)) return RedirectToAction("Login", "Account");
            var e = email.ToLower();

            var req = await _context.AjoJoinRequests.FirstOrDefaultAsync(r => r.Id == id && r.UserEmail.ToLower() == e);
            if (req == null || req.Status != "Pending Review") return Back(err: "Request not found or already decided.");

            req.Status = "Cancelled";
            req.DecidedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return Back(msg: "Request cancelled.");
        }
    }
}