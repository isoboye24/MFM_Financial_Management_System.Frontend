
using MFMFMSF.Core.Interfaces;
using MFMFMSF.Core.Models.Reports;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MFMFMSF.UI.Features.Reports.ViewModels
{
    public class FSReportViewModel : INotifyPropertyChanged
    {
        private readonly IReportService _reportService;

        public ObservableCollection<FinancialSummaryMonthlyReportListItem> Reports { get; }
            = new();

        private readonly List<FinancialSummaryMonthlyReportListItem>
            _selectedPeriodReports = new();

        private CancellationTokenSource? _searchCancellationTokenSource;

        private const int SearchPageSize = 10;

        private int _searchRequestVersion;

        private int _currentPage = 1;

        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                if (_currentPage == value)
                    return;

                _currentPage = value;
                OnPropertyChanged();
            }
        }

        private int _totalReports;

        public int TotalReports
        {
            get => _totalReports;
            set
            {
                if (_totalReports == value)
                    return;

                _totalReports = value;
                OnPropertyChanged();
            }
        }

        private string _searchText = string.Empty;

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText == value)
                    return;

                _searchText = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(IsSearching));

                CurrentSearchPage = 1;

                _ = SearchReportsAsync();
            }
        }

        public bool IsSearching =>
            !string.IsNullOrWhiteSpace(SearchText);

        private int _currentSearchPage = 1;

        public int CurrentSearchPage
        {
            get => _currentSearchPage;
            private set
            {
                if (_currentSearchPage == value)
                    return;

                _currentSearchPage = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(IsPreviousSearchPageEnabled));
                OnPropertyChanged(nameof(IsNextSearchPageEnabled));
            }
        }

        private int _totalSearchRecords;

        public int TotalSearchPages =>
            (int)Math.Ceiling(
                (double)_totalSearchRecords / SearchPageSize);

        public bool IsSearchPaginationVisible =>
            IsSearching && _totalSearchRecords > SearchPageSize;

        public bool IsPreviousSearchPageEnabled =>
            CurrentSearchPage > 1;

        public bool IsNextSearchPageEnabled =>
            CurrentSearchPage < TotalSearchPages;

        public FSReportViewModel(IReportService reportService)
        {
            _reportService = reportService;
        }

        // =====================================================
        // LOAD ORIGINAL REPORTS
        // =====================================================

        public async Task LoadReportsAsync(int page, int pageSize)
        {
            var result = await _reportService.GetAllAsync(page, pageSize);

            // Cache the original report list.
            _selectedPeriodReports.Clear();
            _selectedPeriodReports.AddRange(result.Reports);

            CurrentPage = page;
            TotalReports = result.TotalItems;

            // Do not overwrite active search results.
            if (IsSearching)
                return;

            Reports.Clear();

            foreach (var report in _selectedPeriodReports)
                Reports.Add(report);
        }

        // =====================================================
        // SEARCH
        // =====================================================

        private async Task SearchReportsAsync()
        {
            _searchCancellationTokenSource?.Cancel();
            _searchCancellationTokenSource?.Dispose();

            _searchCancellationTokenSource =
                new CancellationTokenSource();

            var cancellationToken =
                _searchCancellationTokenSource.Token;

            // Identify this particular search request.
            var requestVersion = ++_searchRequestVersion;

            var searchTerm = SearchText.Trim();

            // Restore original reports when search is cleared.
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                _totalSearchRecords = 0;
                CurrentSearchPage = 1;

                OnPropertyChanged(nameof(TotalSearchPages));
                OnPropertyChanged(nameof(IsSearchPaginationVisible));
                OnPropertyChanged(nameof(IsNextSearchPageEnabled));

                RestoreSelectedPeriodReports();

                return;
            }

            try
            {
                // Debounce.
                await Task.Delay(400, cancellationToken);

                var result = await _reportService.SearchAsync(
                    searchTerm,
                    1,
                    SearchPageSize);

                cancellationToken.ThrowIfCancellationRequested();

                // Ignore results from older searches.
                if (requestVersion != _searchRequestVersion)
                    return;

                _totalSearchRecords = result.TotalAmountOfRecords;

                CurrentSearchPage = 1;

                OnPropertyChanged(nameof(TotalSearchPages));
                OnPropertyChanged(nameof(IsSearchPaginationVisible));
                OnPropertyChanged(nameof(IsNextSearchPageEnabled));

                DisplaySearchResults(result.Items);
            }
            catch (OperationCanceledException)
            {
                // A newer search replaced this request.
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Report search failed: {ex}");
            }
        }

        // =====================================================
        // SEARCH PAGINATION
        // =====================================================

        private async Task LoadSearchPageAsync(int page)
        {
            if (page < 1 || page > TotalSearchPages)
                return;

            if (!IsSearching)
                return;

            var searchTerm = SearchText.Trim();

            var requestVersion = ++_searchRequestVersion;

            try
            {
                var result = await _reportService.SearchAsync(
                    searchTerm,
                    page,
                    SearchPageSize);

                // Ignore results if the user has changed the search.
                if (requestVersion != _searchRequestVersion ||
                    searchTerm != SearchText.Trim())
                {
                    return;
                }

                CurrentSearchPage = page;

                DisplaySearchResults(result.Items);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Search pagination failed: {ex}");
            }
        }

        private void DisplaySearchResults(
            IReadOnlyList<FinancialSummaryMonthlyReportListItem> items)
        {
            Reports.Clear();

            foreach (var report in items)
            {
                Reports.Add(report);
            }
        }

        private void RestoreSelectedPeriodReports()
        {
            Reports.Clear();

            foreach (var report in _selectedPeriodReports)
                Reports.Add(report);
        }

        // =====================================================
        // PROPERTY CHANGED
        // =====================================================

        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
