using MFMFMSF.Core.Interfaces;
using MFMFMSF.Core.Models.WorkersNotes;
using System.Net.Http.Json;

namespace MFMFMSF.Infrastructure.Service
{
    public class WorkerNoteService : IWorkerNoteService
    {
        private readonly HttpClient _httpClient;

        private const string Endpoint = "api/member-notes";

        public WorkerNoteService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task CreateAsync(CreateWorkerNoteRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync(Endpoint, request);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Failed to create worker note.\n" +
                    $"Status: {(int)response.StatusCode} ({response.StatusCode})\n" +
                    $"Response: {responseContent}");
            }
        }

        public async Task<IReadOnlyList<WorkerNoteByWorkerIdListItem>> GetAllByWorkerIdAsync(Guid memberId)
        {
            var notes = await _httpClient.GetFromJsonAsync<List<WorkerNoteByWorkerIdListItem>>($"{Endpoint}/{memberId}/by-member-id");
            return notes ?? [];
        }

        public async Task<WorkerNoteDetail> GetByIdAsync(Guid id)
        {
            var worker = await _httpClient.GetFromJsonAsync<WorkerNoteDetail>($"{Endpoint}/{id}");
            return worker ?? throw new InvalidOperationException("Worker note not found.");
        }

        public async Task UpdateAsync(Guid id, UpdateWorkerNoteRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync($"{Endpoint}/{id}", request);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(Guid id)
        {
            var response = await _httpClient.DeleteAsync($"{Endpoint}/{id}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<bool> Exists(string noteTitle, Guid memberId, Guid? excludeId = null)
        {
            var url = $"{Endpoint}/exists" +
                      $"?noteTitle={noteTitle}" +
                      $"&memberId={memberId}";

            if (excludeId.HasValue)
            {
                url += $"&excludeId={excludeId.Value}";
            }

            var response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<bool>();
        }
    }
}
