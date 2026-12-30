using MFMFMSF.Core.Interfaces;
using MFMFMSF.Core.Models.Reports;
using MFMFMSF.Core.Models.Reports.Create;
using MFMFMSF.Core.Models.Reports.PDF;
using System.Net.Http.Json;

namespace MFMFMSF.Infrastructure.Service
{
    public class ReportService : IReportService
    {
        private readonly HttpClient _httpClient;

        private const string Endpoint = "api/financial-summary-monthly-reports";

        public ReportService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task CreateAsync(CreateMonthlyReportRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync(
                Endpoint,
                request);

            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(Guid id)
        {
            var response = await _httpClient.DeleteAsync($"{Endpoint}/{id}/permanent");

            response.EnsureSuccessStatusCode();
        }

        public async Task<(IReadOnlyList<FinancialSummaryMonthlyReportListItem> Reports, int TotalItems)> GetAllAsync(int page, int recordsPerPage)
        {
            var response = await _httpClient.GetAsync($"{Endpoint}?page={page}&recordsPerPage={recordsPerPage}");

            response.EnsureSuccessStatusCode();

            var reports = await response.Content.ReadFromJsonAsync<List<FinancialSummaryMonthlyReportListItem>>() ?? new List<FinancialSummaryMonthlyReportListItem>();

            const string headerName = "Total-amount-of-records";

            if (!response.Headers.TryGetValues(headerName, out var headerValues) || !int.TryParse(headerValues.FirstOrDefault(), out var totalItems))
            {
                throw new InvalidOperationException($"The API response does not contain a valid '{headerName}' header.");
            }

            return (reports, totalItems);
        }

        public async Task<FinancialSummaryMonthlyReportPDF> GetPDFDataAsync(Guid id)
        {
            var response = await _httpClient.GetAsync( $"{Endpoint}/{id}/pdf-data");

            response.EnsureSuccessStatusCode();

            var report = await response.Content.ReadFromJsonAsync<FinancialSummaryMonthlyReportPDF>();

            return report ?? throw new InvalidOperationException("The API returned no PDF report data.");
        }

        public async Task<byte[]> GetPDFAsync(Guid id)
        {
            var response = await _httpClient.GetAsync($"{Endpoint}/{id}/pdf");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsByteArrayAsync();
        }

        public async Task<bool> Exists(int year, int month)
        {
            var url = $"{Endpoint}/exists" +
                      $"?year={year}" +
                      $"&month={month}";

            var response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<bool>();
        }

        public async Task<ReportSearchResult> SearchAsync(string searchTerm, int page, int recordsPerPage)
        {
            var url = $"{Endpoint}/search" +
             $"?searchTerm={Uri.EscapeDataString(searchTerm)}" +
             $"&page={page}" +
             $"&recordsPerPage={recordsPerPage}";

            var response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            var reports = await response.Content
                .ReadFromJsonAsync<List<FinancialSummaryMonthlyReportListItem>>();

            var totalCount = 0;

            if (response.Headers.TryGetValues(
                "Total-amount-of-records", out var values))
            {
                int.TryParse(values.FirstOrDefault(), out totalCount);
            }

            return new ReportSearchResult
            {
                Items = reports ?? [],
                TotalAmountOfRecords = totalCount
            };
        }
    }
}
