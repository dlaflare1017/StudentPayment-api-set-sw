namespace StudentPaymentApi.ViewModels
{
    public class StudentPaymentViewModel
    {
        public string? FullName { get; set; }
        public int AdmissionYear { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal AnnualFee { get; set; }
        public decimal Delta { get; set; } // Overpayment (>0) or debt (<0)
    }
} 