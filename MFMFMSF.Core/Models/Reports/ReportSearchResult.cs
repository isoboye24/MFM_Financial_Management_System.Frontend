namespace MFMFMSF.Core.Models.Reports
{
    public class ReportSearchResult
    {
        public IReadOnlyList<FinancialSummaryMonthlyReportListItem> Items { get; set; } = [];
        public int TotalAmountOfRecords { get; set; }
    }
}
