using MFMFMSF.Core.Models.Givings;

namespace MFMFMSF.Core.Models.GivingCategories
{
    public class GivingSearchResult
    {
        public IReadOnlyList<GivingListItem> Items { get; set; } = [];
        public int TotalAmountOfRecords { get; set; }
    }
}
