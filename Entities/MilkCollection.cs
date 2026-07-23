using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SmartDairy.Entities
{
    public class MilkCollection
    {
        [Key]
        public int CollectionId { get; set; }

        public int FarmerId { get; set; }

        public DateTime CollectionDate { get; set; }

        public string Shift { get; set; } = string.Empty;

        public string AnimalType { get; set; } = string.Empty;

        public decimal Liters { get; set; }

        public decimal Fat { get; set; }

        public decimal SNF { get; set; }

        public decimal Rate { get; set; }

        public decimal Amount { get; set; }

        [ForeignKey(nameof(FarmerId))]
        [JsonIgnore]
        public Farmer? Farmer { get; set; }
    }
}