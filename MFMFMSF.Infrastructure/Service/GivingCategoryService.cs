using MFMFMSF.Core.Interfaces;
using MFMFMSF.Core.Models.GivingCategories;
using System.Net.Http.Json;

namespace MFMFMSF.Infrastructure.Service
{
    public class GivingCategoryService : IGivingCategoryService
    {
        private readonly HttpClient _httpClient;

        private const string Endpoint = "api/categories";

        public GivingCategoryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // ==========================================
        // CREATE
        // ==========================================
        public async Task CreateAsync(string name)
        {
            var request = new CreateGivingCategoryRequest
            {
                Name = name
            };

            var response = await _httpClient.PostAsJsonAsync(Endpoint, request);

            response.EnsureSuccessStatusCode();
        }

        // ==========================================
        // GET ALL
        // ==========================================
        public async Task<IReadOnlyList<GivingCategoryListItem>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync(
                $"{Endpoint}?Page=1&RecordsPerPage=100");

            response.EnsureSuccessStatusCode();

            var categories =
                await response.Content.ReadFromJsonAsync<
                    List<GivingCategoryListItem>>();

            return categories ?? [];
        }

        // ==========================================
        // GET BY ID
        // ==========================================
        public async Task<GivingCategoryDetail> GetByIdAsync(Guid id)
        {
            var response =
                await _httpClient.GetAsync(
                    $"{Endpoint}/{id}");

            response.EnsureSuccessStatusCode();

            var category =
                await response.Content
                    .ReadFromJsonAsync<GivingCategoryDetail>();

            if (category == null)
            {
                throw new InvalidOperationException(
                    "The giving category could not be loaded.");
            }

            return category;
        }

        public async Task UpdateAsync(Guid id, string name)
        {
            var request = new UpdateGivingCategoryRequest
            {
                Name = name
            };

            var response =
                await _httpClient.PutAsJsonAsync(
                    $"{Endpoint}/{id}",
                    request);

            response.EnsureSuccessStatusCode();
        }

        // ==========================================
        // DELETE
        // ==========================================
        public async Task DeleteAsync(Guid id)
        {
            var response = await _httpClient.DeleteAsync($"{Endpoint}/{id}");

            response.EnsureSuccessStatusCode();
        }

        public async Task<bool> Exists(string name)
        {
            var url = $"{Endpoint}/exists" +
                      $"?name={Uri.EscapeDataString(name)}";

            var response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<bool>();
        }
    }

}
