using System.ComponentModel.DataAnnotations;

namespace StudentPaymentApi.Models
{
    public class PriceList
    {
        [Key]
        public string SpecialtyCode { get; set; } = null!;
        public string SpecialtyName { get; set; } = null!;
        public decimal AnnualFee { get; set; }
    }
}
