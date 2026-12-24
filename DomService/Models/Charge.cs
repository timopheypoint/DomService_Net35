namespace DomService.Models
{
    public class Charge
    {
        public ServiceType Service { get; set; }
        public decimal Amount { get; set; }
        public string Period { get; set; }
        public bool IsSelected { get; set; }

        public Charge(ServiceType service, decimal amount, string period)
        {
            Service = service;
            Amount = amount;
            Period = period;
            IsSelected = true;
        }
    }
}
