using System;
using System.Collections.Generic;

namespace Dabbasheth.Models
{
    public class AjoJoinRequest
    {
        public int Id { get; set; }
        public int ThriftGroupId { get; set; }
        public ThriftGroup? ThriftGroup { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending Review"; // Pending Review | Approved | Rejected | Cancelled
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DecidedAt { get; set; }
        public string? DecidedBy { get; set; }
        public string? DecisionNote { get; set; }
        public int? AssignedPayoutOrder { get; set; }
    }

    public class JoinRequestRow
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public decimal GroupAmount { get; set; }
        public int Members { get; set; }
        public int Capacity { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime RequestedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? DecidedAt { get; set; }
        public string? DecisionNote { get; set; }
        public int? AssignedPayoutOrder { get; set; }
        public int NextFreeSlot { get; set; }
    }

    public class JoinRequestsViewModel
    {
        public List<JoinRequestRow> Pending { get; set; } = new();
        public List<JoinRequestRow> Decided { get; set; } = new();
    }
}