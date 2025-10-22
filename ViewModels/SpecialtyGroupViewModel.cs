using System.Collections.Generic;

namespace StudentPaymentApi.ViewModels
{
    public class SpecialtyGroupViewModel
    {
        public string SpecialtyCode { get; set; } = string.Empty;
        public string SpecialtyName { get; set; } = string.Empty;
        public List<StudentPaymentViewModel> Students { get; set; } = new();
    }
} 