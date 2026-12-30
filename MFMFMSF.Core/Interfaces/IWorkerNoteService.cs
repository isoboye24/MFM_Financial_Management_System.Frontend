using MFMFMSF.Core.Models.WorkersNotes;

namespace MFMFMSF.Core.Interfaces
{
    public interface IWorkerNoteService
    {
        Task<bool> Exists(string noteTitle, Guid memberId, Guid? excludeId = null);
        Task CreateAsync(CreateWorkerNoteRequest request);
        Task<IReadOnlyList<WorkerNoteByWorkerIdListItem>> GetAllByWorkerIdAsync(Guid memberId);
        Task<WorkerNoteDetail> GetByIdAsync(Guid id);
        Task UpdateAsync(Guid id, UpdateWorkerNoteRequest request);
        Task DeleteAsync(Guid id);
    }
}
