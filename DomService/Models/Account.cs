using System.Collections.Generic;

namespace DomService.Models
{
    public class Account
    {
        public string AccountNumber { get; set; }
        public string OwnerName { get; set; }
        public string Address { get; set; }
        public List<Charge> Charges { get; set; }

        public Account(string number, string owner, string address)
        {
            AccountNumber = number;
            OwnerName = owner;
            Address = address;
            Charges = new List<Charge>();
        }

        public decimal GetTotalDebt()
        {
            decimal total = 0;
            foreach (Charge c in Charges)
                total += c.Amount;
            return total;
        }

        public decimal GetSelectedTotal()
        {
            decimal total = 0;
            foreach (Charge c in Charges)
            {
                if (c.IsSelected)
                    total += c.Amount;
            }
            return total;
        }
    }
}
