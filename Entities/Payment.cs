using System.ComponentModel.DataAnnotations;

namespace SmartDairy.Entities
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        public int FarmerId { get; set; }

        public DateTime PaymentDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string PaymentMode { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";


        // Navigation Property
        public Farmer Farmer { get; set; }
    }
}