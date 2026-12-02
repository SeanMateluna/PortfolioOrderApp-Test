using System;

namespace PortfolioOrderApp.Test.Models
{
    public class DepositRequest
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string ReceiptFileName { get; set; }
        public DateTime RequestedAtUtc { get; set; }
        public string Status { get; set; }
    }
}
