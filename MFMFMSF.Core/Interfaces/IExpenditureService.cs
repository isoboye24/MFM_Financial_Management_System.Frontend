using MFMFMSF.Core.Models.Expenditures;

namespace MFMFMSF.Core.Interfaces
{
    public interface IExpenditureService
    {
        Task<bool> Exists(string summary, DateTime date, Guid? excludeId = null);
        Task CreateAsync(CreateExpenditureRequest request);
        Task<IReadOnlyList<ExpenditureListItem>> GetAllAsync();
        Task<IReadOnlyList<ExpendituresByMonthAndYear>> GetByMonthAndYearAsync(int month, int year, int page, int recordsPerPage);
        Task<ExpenditureDetail> GetByIdAsync(Guid id);
        Task UpdateAsync(Guid id, UpdateExpenditureRequest request);
        Task DeleteAsync(Guid id);

        Task<MonthlyExpendituresSatistics> GetMonthlyStatisticsAsync(int month, int year);
        Task<AnnualExpendituresSatistics> GetAnnualStatisticsAsync(int year);
        Task<TotalExpendituresStatistics> GetTotalStatisticsAsync();

        Task<ExpenditureSearchResult> SearchAsync(string searchTerm, int page, int recordsPerPage);
    }
}
