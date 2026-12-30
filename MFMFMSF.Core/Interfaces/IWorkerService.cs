using MFMFMSF.Core.Models.Workers;

namespace MFMFMSF.Core.Interfaces
{
    public interface IWorkerService
    {
        Task<bool> Exists(string FirstName, string LastName, string PhoneNumber, Guid? excludeId = null);
        Task CreateAsync(CreateWorkerRequest request);
        Task<string> UploadImageAsync(string imagePath);

        Task<IReadOnlyList<WorkersListItem>> GetAllAsync();
        Task<WorkerDetail> GetByIdAsync(Guid id);
        Task UpdateAsync(Guid id, UpdateWorkerRequest request);
        Task DeleteAsync(Guid id);

        Task<TotalMemberStatistics> GetTotalStatisticsAsync();

        Task<WorkerSearchResult> SearchAsync(string searchTerm, int page, int recordsPerPage);
    }
}
