using MFMFMSF.Core.Models.Scripture;

namespace MFMFMSF.Core.Interfaces
{
    public interface IScriptureService
    {
        Task<bool> Exists();
        Task<ScriptureDTO?> GetFirstAsync();
        Task<ScriptureDetail> GetByIdAsync(Guid id);
        Task CreateAsync(CreateScriptureRequest request);
        Task UpdateAsync(Guid id, UpdateScriptureRequest request);
        Task DeleteAsync(Guid id);
    }
}
