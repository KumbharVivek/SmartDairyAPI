using System.ComponentModel.DataAnnotations;

namespace SmartDairy.Entities
{
    public class Farmer
    {
        [Key]
        public int FarmerId { get; set; }

        public string FarmerCode { get; set; } = string.Empty;

        public string FarmerName { get; set; } = string.Empty;

        public string Mobile { get; set; } = string.Empty;

        public string Village { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;


        // Navigation Property - Milk Collection
        public ICollection<MilkCollection> MilkCollections { get; set; }
            = new List<MilkCollection>();


        // Navigation Property - Payment
        public ICollection<Payment> Payments { get; set; }
            = new List<Payment>();
    }
}