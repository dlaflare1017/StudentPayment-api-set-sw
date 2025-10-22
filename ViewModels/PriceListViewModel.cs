namespace StudentPaymentApi.ViewModels
{
    /// <summary>
    /// ViewModel for PriceList entity for API responses.
    /// </summary>
    public class PriceListViewModel
    {
        public string SpecialtyCode { get; set; } = null!;
        public string SpecialtyName { get; set; } = null!;
        public decimal AnnualFee { get; set; }
    }
} 