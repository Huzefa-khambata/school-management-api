namespace HSMS.API.BO
{
    // An online payment that a parent has started
    public class OnlinePaymentBO
    {
        public string? OrderId { get; set; }
        public int Amount { get; set; }
    }
}
