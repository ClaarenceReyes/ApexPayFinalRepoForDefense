namespace ApexPay
{
    internal sealed class ManualPayrollLineItem
    {
        public bool IsEarning { get; set; }
        public string Description { get; set; } = "";
        public decimal? MonthlyRate { get; set; }
        public decimal? DailyRate { get; set; }
        public decimal Amount { get; set; }
        public decimal? Percentage { get; set; }
        public bool IsAmountManual { get; set; }
    }
}
