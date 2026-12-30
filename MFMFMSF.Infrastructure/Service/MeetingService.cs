using MFMFMSF.Core.Interfaces;
using MFMFMSF.Core.Models.Meetings;
using System.Net.Http.Json;

namespace MFMFMSF.Infrastructure.Service
{
    public class MeetingService : IMeetingService
    {
        private readonly HttpClient _httpClient;

        private const string Endpoint = "api/meetings";

        public MeetingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task CreateAsync(CreateMeetingRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync(
                Endpoint,
                request);

            response.EnsureSuccessStatusCode();
        }

        public async Task<IReadOnlyList<MeetingListItem>> GetAllAsync()
        {
            var meetings = await _httpClient.GetFromJsonAsync<
                List<MeetingListItem>>(
                    $"{Endpoint}?Page=1&RecordsPerPage=100");

            return meetings ?? [];
        }

        public async Task<MeetingDetail> GetByIdAsync(Guid id)
        {
            var meeting = await _httpClient.GetFromJsonAsync<MeetingDetail>(
                $"{Endpoint}/{id}");

            return meeting
                ?? throw new InvalidOperationException("Meeting not found.");
        }

        public async Task UpdateAsync(Guid id, UpdateMeetingRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"{Endpoint}/{id}",
                request);

            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(Guid id)
        {
            var response = await _httpClient.DeleteAsync(
                $"{Endpoint}/{id}");

            response.EnsureSuccessStatusCode();
        }

        public async Task<IReadOnlyList<MeetingsByMonthAndYear>> GetByMonthAndYearAsync(int month, int year, int page, int recordsPerPage)
        {
            var url = $"{Endpoint}/by-month-year" + $"?month={month}" + $"&year={year}" + $"&page={page}" + $"&recordsPerPage={recordsPerPage}";

            var meetings = await _httpClient.GetFromJsonAsync<List<MeetingsByMonthAndYear>>(url);

            return meetings ?? new List<MeetingsByMonthAndYear>();
        }

        public async Task<MeetingSearchResult> SearchAsync(string searchTerm, int page, int recordsPerPage)
        {
            var url = $"{Endpoint}/search" +
             $"?searchTerm={Uri.EscapeDataString(searchTerm)}" +
             $"&page={page}" +
             $"&recordsPerPage={recordsPerPage}";

            var response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            var meetings = await response.Content
                .ReadFromJsonAsync<List<MeetingListItem>>();

            var totalCount = 0;

            if (response.Headers.TryGetValues(
                "Total-amount-of-records", out var values))
            {
                int.TryParse(values.FirstOrDefault(), out totalCount);
            }

            return new MeetingSearchResult
            {
                Items = meetings ?? [],
                TotalAmountOfRecords = totalCount
            };
        }

        public async Task<bool> Exists(string minister, int year, int month, int day, Guid meetingCategoryId, Guid? excludeId = null)
        {
            var url = $"{Endpoint}/exists" +
                      $"?minister={Uri.EscapeDataString(minister)}" +
                      $"&year={year}" +
                      $"&month={month}" +
                      $"&day={day}" +
                      $"&meetingCategoryId={Uri.EscapeDataString(meetingCategoryId.ToString())}";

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