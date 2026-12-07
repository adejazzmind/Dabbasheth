using System;
using System.Collections.Generic;

namespace Dabbasheth.Models
{
    public class AjoGroupCard
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int DurationMonths { get; set; }
        public int Members { get; set; }
        public int Capacity { get; set; }
        public string State { get; set; } = "Open"; // Open | Pending | Joined | Full
    }

    public class AjoMyRequest
    {
        public int Id { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime RequestedAt { get; set; }
        public DateTime? DecidedAt { get; set; }
        public string? DecisionNote { get; set; }
        public int? AssignedPayoutOrder { get; set; }
    }

    public class AjoMyGroup
    {
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int PayoutOrder { get; set; }
        public bool HasCollected { get; set; }
        public int Members { get; set; }
        public int Capacity { get; set; }
    }

    public class AjoBrowseViewModel
    {
        public List<AjoGroupCard> Groups { get; set; } = new();
        public List<AjoMyRequest> Requests { get; set; } = new();
        public List<AjoMyGroup> MyGroups { get; set; } = new();
    }
}