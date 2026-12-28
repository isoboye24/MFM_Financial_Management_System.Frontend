using MFMFMSF.Core.Interfaces;
using MFMFMSF.Core.Models.Scripture;
using System.Net.Http.Json;

namespace MFMFMSF.Infrastructure.Service
{
    public class ScriptureService : IScriptureService
    {
        private readonly HttpClient _httpClient;

        private const string Endpoint = "api/scripture";

        public ScriptureService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> Exists()
        {
            var url = $"{Endpoint}/exists";

            var response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<bool>();
        }

        public async Task<ScriptureDTO?> GetFirstAsync()
        {
            var response = await _httpClient.GetAsync($"{Endpoint}");
            response.EnsureSuccessStatusCode();

            var scripture = await response.Content.ReadFromJsonAsync<ScriptureDTO>();

            return scripture;
        }

        public async Task CreateAsync(CreateScriptureRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync(Endpoint, request);
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateAsync(Guid id, UpdateScriptureRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync($"{Endpoint}/{id}", request);

            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(Guid id)
        {
            var response = await _httpClient.DeleteAsync($"{Endpoint}/{id}");

            response.EnsureSuccessStatusCode();
        }

        public async Task<ScriptureDetail> GetByIdAsync(Guid id)
        {
            var scripture = await _httpClient.GetFromJsonAsync<ScriptureDetail>($"{Endpoint}/{id}");

            return scripture ?? throw new InvalidOperationException("Scripture not found.");
        }
    }
}
