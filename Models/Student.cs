using StudentPaymentApi.Models;

namespace StudentPaymentApi.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public int AdmissionYear { get; set; }
        public string SpecialtyCode { get; set; } = null!;
        public decimal PaidAmount { get; set; }
        public PriceList Specialty { get; set; } = null!;
    }
}
