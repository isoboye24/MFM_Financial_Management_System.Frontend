using MFMFMSF.Core.Models.GivingCategories;

namespace MFMFMSF.Core.Interfaces
{
    public interface IGivingCategoryService
    {
        Task<bool> Exists(string name);
        Task CreateAsync(string name);
        Task<IReadOnlyList<GivingCategoryListItem>> GetAllAsync();
        Task<GivingCategoryDetail> GetByIdAsync(Guid id);
        Task UpdateAsync(Guid id, string name);
        Task DeleteAsync(Guid id);
    }
}
