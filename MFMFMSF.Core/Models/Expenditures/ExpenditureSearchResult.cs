namespace MFMFMSF.Core.Models.Expenditures
{
    public class ExpenditureSearchResult
    {
        public IReadOnlyList<ExpenditureListItem> Items { get; set; } = [];
        public int TotalAmountOfRecords { get; set; }
    }
}
