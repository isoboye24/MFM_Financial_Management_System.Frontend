using MFMFMSF.Core.Interfaces;
using MFMFMSF.Core.Models.Expenditures;
using MFMFMSF.Core.Models.Givings;
using MFMFMSF.UI.Navigation;
using MFMFMSF.UI.Utilities;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace MFMFMSF.UI.Features.OtherIncome.ViewModels
{
    public class OtherIncomeViewModel : INotifyPropertyChanged
    {
        private readonly INavigationService _navigationService;
        private readonly IGivingService _givingService;
        private readonly IExpenditureService _expenditureService;
        private readonly IGivingCategoryService _givingCategoryService;

        public OtherIncomeViewModel(INavigationService navigationService, IGivingService givingService, IExpenditureService expenditureService, IGivingCategoryService givingCategoryService)
        {
            _navigationService = navigationService;
            _givingService = givingService;
            _expenditureService = expenditureService;
            _givingCategoryService = givingCategoryService;

            SelectedMonth = DateTime.Now.Month;
            SelectedYear = DateTime.Now.Year;
        }

        // =====================================================
        // PREVIOUS MONTH STATISTICS
        // =====================================================

        private MonthlyGivingStatistics _previousMonthGivingStatistics = new();

        private MonthlyExpendituresSatistics _previousMonthExpendituresStatistics = new();

        private string _comparisonText = string.Empty;

        public string ComparisonText
        {
            get => _comparisonText;
            private set
            {
                if (_comparisonText == value)
                    return;

                _comparisonText = value;
                OnPropertyChanged();
            }
        }

        // =====================================================
        // TREND INDICATORS
        // =====================================================

        private TrendIndicator _offeringsTrend = new();
        public TrendIndicator OfferingsTrend
        {
            get => _offeringsTrend;
            private set
            {
                _offeringsTrend = value;
                OnPropertyChanged();
            }
        }

        private TrendIndicator _tithesTrend = new();
        public TrendIndicator TithesTrend
        {
            get => _tithesTrend;
            private set
            {
                _tithesTrend = value;
                OnPropertyChanged();
            }
        }

        private TrendIndicator _seedsTrend = new();
        public TrendIndicator SeedsTrend
        {
            get => _seedsTrend;
            private set
            {
                _seedsTrend = value;
                OnPropertyChanged();
            }
        }

        private TrendIndicator _otherIncomeTrend = new();
        public TrendIndicator OtherIncomeTrend
        {
            get => _otherIncomeTrend;
            private set
            {
                _otherIncomeTrend = value;
                OnPropertyChanged();
            }
        }

        private TrendIndicator _expendituresTrend = new();
        public TrendIndicator ExpendituresTrend
        {
            get => _expendituresTrend;
            private set
            {
                _expendituresTrend = value;
                OnPropertyChanged();
            }
        }


        public async Task LoadDataAsync()
        {
            // Calculate the previous month, including January -> December.
            var selectedDate = new DateTime(SelectedYear, SelectedMonth, 1);
            var previousDate = selectedDate.AddMonths(-1);

            // Request current and previous month statistics.
            var currentGivingTask =
                _givingService.GetMonthlyStatisticsAsync(
                    SelectedMonth, SelectedYear);

            var previousGivingTask =
                _givingService.GetMonthlyStatisticsAsync(
                    previousDate.Month, previousDate.Year);

            var currentExpenditureTask =
                _expenditureService.GetMonthlyStatisticsAsync(
                    SelectedMonth, SelectedYear);

            var previousExpenditureTask =
                _expenditureService.GetMonthlyStatisticsAsync(
                    previousDate.Month, previousDate.Year);

            await Task.WhenAll(
                currentGivingTask,
                previousGivingTask,
                currentExpenditureTask,
                previousExpenditureTask);

            MonthlyGivingStatistics = await currentGivingTask;
            _previousMonthGivingStatistics = await previousGivingTask;

            MonthlyExpendituresStatistics = await currentExpenditureTask;
            _previousMonthExpendituresStatistics = await previousExpenditureTask;

            ComparisonText = $"vs {previousDate.ToString("MMM yyyy")}";

            // Income increases are positive; decreases are negative.
            OfferingsTrend = CalculateTrend(
                MonthlyGivingStatistics.MonthlyOfferings,
                _previousMonthGivingStatistics.MonthlyOfferings,
                higherIsBetter: true);

            TithesTrend = CalculateTrend(
                MonthlyGivingStatistics.MonthlyTithes,
                _previousMonthGivingStatistics.MonthlyTithes,
                higherIsBetter: true);

            SeedsTrend = CalculateTrend(
                MonthlyGivingStatistics.MonthlySeeds,
                _previousMonthGivingStatistics.MonthlySeeds,
                higherIsBetter: true);

            OtherIncomeTrend = CalculateTrend(
                MonthlyGivingStatistics.MonthlyOtherIncome,
                _previousMonthGivingStatistics.MonthlyOtherIncome,
                higherIsBetter: true);

            // Increased expenditure is shown in red.
            ExpendituresTrend = CalculateTrend(
                MonthlyExpendituresStatistics.MonthlyExpenditures,
                _previousMonthExpendituresStatistics.MonthlyExpenditures,
                higherIsBetter: false);




            await LoadGivingsAsync(1);
        }


        // =====================================================
        // SELECTED PERIOD
        // =====================================================

        private int _selectedMonth;
        public int SelectedMonth
        {
            get => _selectedMonth;
            private set
            {
                if (_selectedMonth == value)
                    return;

                _selectedMonth = value;
                OnPropertyChanged();
            }
        }

        private int _selectedYear;
        public int SelectedYear
        {
            get => _selectedYear;
            private set
            {
                if (_selectedYear == value)
                    return;

                _selectedYear = value;
                OnPropertyChanged();
            }
        }



        // =====================================================
        // MONTHLY STATISTICS
        // =====================================================
        private MonthlyGivingStatistics _monthlyGivingStatistics = new();

        public MonthlyGivingStatistics MonthlyGivingStatistics
        {
            get => _monthlyGivingStatistics;
            private set
            {
                _monthlyGivingStatistics = value;
                OnPropertyChanged();
            }
        }

        private MonthlyExpendituresSatistics _monthlyExpendituresStatistics = new();

        public MonthlyExpendituresSatistics MonthlyExpendituresStatistics
        {
            get => _monthlyExpendituresStatistics;
            private set
            {
                _monthlyExpendituresStatistics = value;
                OnPropertyChanged();
            }
        }

        // =====================================================
        // CALCULATE MONTH-ON-MONTH CHANGE
        // =====================================================

        private static TrendIndicator CalculateTrend(
            decimal current,
            decimal previous,
            bool higherIsBetter)
        {
            // Avoid division by zero.
            if (previous == 0)
            {
                if (current == 0)
                {
                    return new TrendIndicator
                    {
                        Percentage = "0.0%",
                        TrendArrow = "→",
                        TrendForeground = Brushes.Gray
                    };
                }

                return new TrendIndicator
                {
                    Percentage = "New",
                    TrendArrow = "↑",
                    TrendForeground = higherIsBetter
                        ? Brushes.SeaGreen
                        : Brushes.IndianRed
                };
            }

            var change = ((current - previous) / previous) * 100m;

            if (change == 0)
            {
                return new TrendIndicator
                {
                    Percentage = "0.0%",
                    TrendArrow = "→",
                    TrendForeground = Brushes.Gray
                };
            }

            bool increased = change > 0;
            bool positiveTrend = increased == higherIsBetter;

            return new TrendIndicator
            {
                Percentage = $"{Math.Abs(change):0.0}%",
                TrendArrow = increased ? "↑" : "↓",
                TrendForeground = positiveTrend
                    ? Brushes.SeaGreen
                    : Brushes.IndianRed
            };
        }

        // =====================================================
        // CHANGE PERIOD
        // =====================================================

        public async Task SetSelectedPeriodAsync(int month, int year)
        {
            if (month < 1 || month > 12)
                throw new ArgumentOutOfRangeException(nameof(month));

            if (year < 1)
                throw new ArgumentOutOfRangeException(nameof(year));

            SelectedMonth = month;
            SelectedYear = year;

            await LoadDataAsync();
        }


        // =====================================================
        // OTHER INCOME LIST
        // =====================================================
        private IReadOnlyList<GivingByMonthAndYear> _givings = [];

        public IReadOnlyList<GivingByMonthAndYear> Givings
        {
            get => _givings;
            private set
            {
                _givings = value;
                OnPropertyChanged();
            }
        }



        // =====================================================
        // SEARCH AND PAGINATION
        // =====================================================

        private const int PageSize = 10;

        public bool ShowPagination => HasPreviousPage || HasNextPage;

        private CancellationTokenSource? _searchCancellationTokenSource;

        private int _searchRequestVersion;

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

                _ = DebounceSearchAsync();
            }
        }

        private int _currentPage = 1;

        public int CurrentPage
        {
            get => _currentPage;
            private set
            {
                if (_currentPage == value)
                    return;

                _currentPage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasPreviousPage));
                OnPropertyChanged(nameof(ShowPagination));
            }
        }


        public int TotalRecords
        {
            get => _totalRecords;
            private set
            {
                if (_totalRecords == value)
                    return;

                _totalRecords = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalPages));
                OnPropertyChanged(nameof(HasNextPage));
            }
        }

        public int TotalPages => (int)Math.Ceiling((double)TotalRecords / PageSize);

        public bool HasPreviousPage => CurrentPage > 1;

        private int _totalRecords;
        private bool _hasNextPage;

        public bool HasNextPage
        {
            get => _hasNextPage;
            private set
            {
                if (_hasNextPage == value)
                    return;

                _hasNextPage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ShowPagination));
            }
        }

        private bool _isLoadingGivings;

        public bool IsLoadingGivings
        {
            get => _isLoadingGivings;
            private set
            {
                if (_isLoadingGivings == value)
                    return;

                _isLoadingGivings = value;
                OnPropertyChanged();
            }
        }

        private string _searchErrorMessage = string.Empty;

        public string SearchErrorMessage
        {
            get => _searchErrorMessage;
            private set
            {
                if (_searchErrorMessage == value)
                    return;

                _searchErrorMessage = value;
                OnPropertyChanged();
            }
        }

        private async Task DebounceSearchAsync()
        {
            _searchCancellationTokenSource?.Cancel();
            _searchCancellationTokenSource?.Dispose();

            _searchCancellationTokenSource = new CancellationTokenSource();

            var token = _searchCancellationTokenSource.Token;

            try
            {
                await Task.Delay(350, token);

                await LoadGivingsAsync(1);
            }
            catch (OperationCanceledException)
            {
                // A newer search was entered.
            }
        }

        private async Task LoadGivingsAsync(int page)
        {
            var requestVersion = Interlocked.Increment(
                ref _searchRequestVersion);

            IsLoadingGivings = true;
            SearchErrorMessage = string.Empty;

            try
            {
                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    // GLOBAL SEARCH
                    var result = await _givingService.SearchAsync(
                        SearchText.Trim(),
                        "Other Income",
                        page,
                        PageSize);

                    // Ignore outdated responses.
                    if (requestVersion != _searchRequestVersion)
                        return;

                    // Map search results to the existing table model.
                    Givings = result.Items.Select(item =>
                        new GivingByMonthAndYear
                        {
                            Id = item.Id,
                            Date = item.Date,
                            Amount = item.Amount,
                            Summary = item.Summary,

                            CategoryName = item.CategoryName,
                            MessageTitle = item.MessageTitle,

                            MeetingId = item.MeetingId,
                            Minister = item.Minister,
                            MeetingCategoryName = item.MeetingCategoryName
                        }).ToList();

                    TotalRecords = result.TotalAmountOfRecords;
                    HasNextPage = page * PageSize < TotalRecords;
                    CurrentPage = page;
                }
                else
                {
                    // NORMAL MONTHLY/YEARLY FILTERING
                    var result = await _givingService.GetByMonthAndYearAsync(
                        SelectedMonth,
                        SelectedYear,
                        "Other Income",
                        page,
                        PageSize);

                    if (requestVersion != _searchRequestVersion)
                        return;

                    Givings = result;

                    TotalRecords = 0;
                    HasNextPage = result.Count == PageSize;
                    CurrentPage = page;
                }
            }
            catch (Exception ex)
            {
                if (requestVersion == _searchRequestVersion)
                {
                    SearchErrorMessage = ex.Message;
                }
            }
            finally
            {
                if (requestVersion == _searchRequestVersion)
                {
                    IsLoadingGivings = false;
                }
            }
        }


        public async Task GoToNextPageAsync()
        {
            if (!HasNextPage || IsLoadingGivings)
                return;

            await LoadGivingsAsync(CurrentPage + 1);
        }

        public async Task GoToPreviousPageAsync()
        {
            if (!HasPreviousPage || IsLoadingGivings)
                return;

            await LoadGivingsAsync(CurrentPage - 1);
        }

        public async Task GoToPageAsync(int page)
        {
            if (page < 1 || IsLoadingGivings)
                return;

            if (!string.IsNullOrWhiteSpace(SearchText) && page > TotalPages)
                return;

            if (string.IsNullOrWhiteSpace(SearchText) && page > CurrentPage + 1)
                return;

            await LoadGivingsAsync(page);
        }


        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
