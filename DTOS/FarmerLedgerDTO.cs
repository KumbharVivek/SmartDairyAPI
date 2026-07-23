namespace SmartDairy.DTO
{
    public class FarmerLedgerDTO
    {
        public int FarmerId { get; set; }

        public string FarmerCode { get; set; } = string.Empty;

        public string FarmerName { get; set; } = string.Empty;

        public decimal TotalMilk { get; set; }

        public decimal TotalMilkAmount { get; set; }

        public decimal TotalPayment { get; set; }

        public decimal Balance { get; set; }

        public List<LedgerMilkDTO> MilkCollections { get; set; } = new();

        public List<LedgerPaymentDTO> Payments { get; set; } = new();
    }
}