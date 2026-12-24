using System;
using System.Collections.Generic;

namespace DomService.Models
{
    public class PaymentRecord
    {
        public string Id { get; set; }
        public string AccountNumber { get; set; }
        public string OwnerName { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string OperatorLogin { get; set; }
        public List<string> Services { get; set; }
        public bool IsCancelled { get; set; }

        public PaymentRecord()
        {
            Id = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
            Date = DateTime.Now;
            Services = new List<string>();
            IsCancelled = false;
        }
    }
}
