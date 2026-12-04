using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dabbasheth.Models
{
    public class ContributionRecord
    {
        public int Id { get; set; }

        public int ThriftPlanId { get; set; }

        [ForeignKey("ThriftPlanId")]
        public ThriftPlan? ThriftPlan { get; set; }

        public string PeriodLabel { get; set; } = string.Empty;
        public decimal AmountPaid { get; set; }
        public DateTime? PaidDate { get; set; }
        public bool IsPaid { get; set; }
    }
}
