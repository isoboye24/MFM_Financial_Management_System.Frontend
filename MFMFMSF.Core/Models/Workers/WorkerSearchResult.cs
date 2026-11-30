namespace MFMFMSF.Core.Models.Workers
{
    public class WorkerSearchResult
    {
        public IReadOnlyList<WorkersListItem> Items { get; set; } = [];
        public int TotalAmountOfRecords { get; set; }
    }
}
