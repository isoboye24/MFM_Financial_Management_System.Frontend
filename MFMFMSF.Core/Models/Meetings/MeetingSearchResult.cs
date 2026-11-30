namespace MFMFMSF.Core.Models.Meetings
{
    public class MeetingSearchResult
    {
        public IReadOnlyList<MeetingListItem> Items { get; set; } = [];
        public int TotalAmountOfRecords { get; set; }
    }
}
