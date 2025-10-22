namespace StudentPaymentApi.ViewModels
{
    /// <summary>
    /// ViewModel for Student entity for API responses.
    /// </summary>
    public class StudentViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public int AdmissionYear { get; set; }
        public string SpecialtyCode { get; set; } = null!;
        public decimal PaidAmount { get; set; }
    }
} 