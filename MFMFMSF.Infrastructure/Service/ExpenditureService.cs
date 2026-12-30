using MFMFMSF.Core.Interfaces;
using MFMFMSF.Core.Models.Expenditures;
using System.Globalization;
using System.Net.Http.Json;

namespace MFMFMSF.Infrastructure.Service
{
    public class ExpenditureService : IExpenditureService
    {
        private readonly HttpClient _httpClient;

        private const string Endpoint = "api/expenditures";

        public ExpenditureService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task CreateAsync(CreateExpenditureRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync(Endpoint, request);

            response.EnsureSuccessStatusCode();
        }

        public async Task<IReadOnlyList<ExpenditureListItem>> GetAllAsync()
        {
            var expenditures = await _httpClient.GetFromJsonAsync<List<ExpenditureListItem>>($"{Endpoint}?Page=1&RecordsPerPage=100");

            return expenditures ?? [];
        }

        public async Task<IReadOnlyList<ExpendituresByMonthAndYear>> GetByMonthAndYearAsync(int month, int year, int page, int recordsPerPage)
        {
            var url = $"{Endpoint}/by-month-year" + $"?month={month}" + $"&year={year}" + $"&page={page}" + $"&recordsPerPage={recordsPerPage}";

            var expenditures = await _httpClient.GetFromJsonAsync<List<ExpendituresByMonthAndYear>>(url);

            return expenditures ?? new List<ExpendituresByMonthAndYear>();
        }

        public async Task<MonthlyExpendituresSatistics> GetMonthlyStatisticsAsync(int month, int year)
        {
            var statistics = await _httpClient.GetFromJsonAsync<MonthlyExpendituresSatistics>($"{Endpoint}/monthly/statistics?month={month}&year={year}");

            return statistics ?? new MonthlyExpendituresSatistics();
        }

        public async Task UpdateAsync(Guid id, UpdateExpenditureRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync($"{Endpoint}/{id}", request);

            response.EnsureSuccessStatusCode();
        }

        public async Task<ExpenditureDetail> GetByIdAsync(Guid id)
        {
            var giving = await _httpClient.GetFromJsonAsync<ExpenditureDetail>($"{Endpoint}/{id}");

            return giving ?? throw new InvalidOperationException("Giving not found.");
        }

        public async Task DeleteAsync(Guid id)
        {
            var response = await _httpClient.DeleteAsync($"{Endpoint}/{id}");

            response.EnsureSuccessStatusCode();
        }

        public async Task<AnnualExpendituresSatistics> GetAnnualStatisticsAsync(int year)
        {
            var statistics = await _httpClient.GetFromJsonAsync<AnnualExpendituresSatistics>($"{Endpoint}/annual/statistics?year={year}");

            return statistics ?? new AnnualExpendituresSatistics();
        }

        public async Task<TotalExpendituresStatistics> GetTotalStatisticsAsync()
        {
            var statistics = await _httpClient.GetFromJsonAsync<TotalExpendituresStatistics>($"{Endpoint}/total/statistics");

            return statistics ?? new TotalExpendituresStatistics();
        }

        public async Task<ExpenditureSearchResult> SearchAsync(string searchTerm, int page, int recordsPerPage)
        {
            var url = $"{Endpoint}/search" +
             $"?searchTerm={Uri.EscapeDataString(searchTerm)}" +
             $"&page={page}" +
             $"&recordsPerPage={recordsPerPage}";

            var response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            var expenditures = await response.Content
                .ReadFromJsonAsync<List<ExpenditureListItem>>();

            var totalCount = 0;

            if (response.Headers.TryGetValues(
                "Total-amount-of-records", out var values))
            {
                int.TryParse(values.FirstOrDefault(), out totalCount);
            }

            return new ExpenditureSearchResult
            {
                Items = expenditures ?? [],
                TotalAmountOfRecords = totalCount
            };
        }

        public async Task<bool> Exists(string summary, DateTime date, Guid? excludeId = null)
        {
            var url = $"{Endpoint}/exists" +
                      $"?summary={Uri.EscapeDataString(summary.Trim())}" +
                      $"&date={date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}";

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
