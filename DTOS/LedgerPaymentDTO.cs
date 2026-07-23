namespace SmartDairy.DTO
{
    public class LedgerPaymentDTO
    {
        public DateTime PaymentDate { get; set; }

        public decimal Amount { get; set; }

        public string PaymentMode { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
    }
}