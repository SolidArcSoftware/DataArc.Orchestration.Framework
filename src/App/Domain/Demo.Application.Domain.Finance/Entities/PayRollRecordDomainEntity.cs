namespace Demo.Application.Domain.Finance.Entities
{
    public class PayRollRecordDomainEntity
    {
        public decimal AnnualSalay { get; set; }
        public string CurrencyCode { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}