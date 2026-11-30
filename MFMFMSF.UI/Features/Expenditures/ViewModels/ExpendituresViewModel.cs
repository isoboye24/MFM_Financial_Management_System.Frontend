using MFMFMSF.Core.Interfaces;
using MFMFMSF.Core.Models.Expenditures;
using MFMFMSF.Core.Models.Givings;
using MFMFMSF.UI.Commands;
using MFMFMSF.UI.Features.Expenditures.Views;
using MFMFMSF.UI.Navigation;
using MFMFMSF.UI.Utilities;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;

namespace MFMFMSF.UI.Features.Expenditures.ViewModels
{
    public class ExpendituresViewModel : INotifyPropertyChanged
    {
        private readonly INavigationService _navigationService;
        private readonly IGivingService _givingService;
        private readonly IExpenditureService _expenditureService;

        public ICommand AddExpenditureCommand { get; }
        public ICommand PreviousSearchPageCommand { get; }
        public ICommand NextSearchPageCommand { get; }


        public INavigationService NavigationService => _navigationService;
        public IGivingService GivingService => _givingService;
        public IExpenditureService ExpenditureService => _expenditureService;


        public ExpendituresViewModel(INavigationService navigationService, IGivingService givingService, IExpenditureService expenditureService)
        {
            _navigationService = navigationService;
            _givingService = givingService;
            _expenditureService = expenditureService;

            AddExpenditureCommand = new RelayCommand(_ => AddExpenditure());
            PreviousSearchPageCommand = new RelayCommand(parameter => _ = LoadSearchPageAsync(CurrentSearchPage - 1));

            NextSearchPageCommand = new RelayCommand(parameter => _ = LoadSearchPageAsync(CurrentSearchPage + 1));

            SelectedMonth = DateTime.Now.Month;
            SelectedYear = DateTime.Now.Year;
        }

        private void AddExpenditure()
        {
            _navigationService.Navigate(new CreateExpenditure(_navigationService, _expenditureService));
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

        public async Task LoadExpendituresAsync()
        {
            // Calculate the previous month, including January -> December.
            var selectedDate = new DateTime(SelectedYear, SelectedMonth, 1);
            var previousDate = selectedDate.AddMonths(-1);

            // Request current and previous month statistics.
            var currentGivingTask = _givingService.GetMonthlyStatisticsAsync(SelectedMonth, SelectedYear);

            var previousGivingTask =  _givingService.GetMonthlyStatisticsAsync(previousDate.Month, previousDate.Year);

            var currentExpenditureTask = _expenditureService.GetMonthlyStatisticsAsync(SelectedMonth, SelectedYear);

            var previousExpenditureTask = _expenditureService.GetMonthlyStatisticsAsync(previousDate.Month, previousDate.Year);

            await Task.WhenAll(currentGivingTask, previousGivingTask, currentExpenditureTask, previousExpenditureTask);

            MonthlyGivingStatistics = await currentGivingTask;
            _previousMonthGivingStatistics = await previousGivingTask;

            MonthlyExpendituresStatistics = await currentExpenditureTask;
            _previousMonthExpendituresStatistics = await previousExpenditureTask;

            ComparisonText = $"vs {previousDate.ToString("MMM yyyy")}";

            // Income increases are positive; decreases are negative.
            OfferingsTrend = CalculateTrend(MonthlyGivingStatistics.MonthlyOfferings, _previousMonthGivingStatistics.MonthlyOfferings, higherIsBetter: true);

            TithesTrend = CalculateTrend(MonthlyGivingStatistics.MonthlyTithes, _previousMonthGivingStatistics.MonthlyTithes, higherIsBetter: true);

            SeedsTrend = CalculateTrend(MonthlyGivingStatistics.MonthlySeeds, _previousMonthGivingStatistics.MonthlySeeds, higherIsBetter: true);

            OtherIncomeTrend = CalculateTrend(MonthlyGivingStatistics.MonthlyOtherIncome, _previousMonthGivingStatistics.MonthlyOtherIncome, higherIsBetter: true);

            // Increased expenditure is shown in red.
            ExpendituresTrend = CalculateTrend(MonthlyExpendituresStatistics.MonthlyExpenditures, _previousMonthExpendituresStatistics.MonthlyExpenditures, higherIsBetter: false);


            var expenditures = await _expenditureService.GetByMonthAndYearAsync(SelectedMonth, SelectedYear, 1, 10);

            _selectedPeriodExpenditures.Clear();
            _selectedPeriodExpenditures.AddRange(expenditures);

            if (!IsSearching)
            {
                Expenditures.Clear();

                foreach (var expenditure in expenditures)
                {
                    Expenditures.Add(expenditure);
                }
            }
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

            await LoadExpendituresAsync();
        }


        // =====================================================
        // EXPENDITURE LIST
        // =====================================================
        private ObservableCollection<ExpendituresByMonthAndYear> _expenditures = [];

        public ObservableCollection<ExpendituresByMonthAndYear> Expenditures
        {
            get => _expenditures;
            private set
            {
                _expenditures = value;
                OnPropertyChanged();
            }
        }


        // =====================================================
        // SEARCH MACHINE
        // =====================================================

        private readonly List<ExpendituresByMonthAndYear> _selectedPeriodExpenditures = new();

        private string _searchText = string.Empty;

        private CancellationTokenSource? _searchCancellationTokenSource;

        private const int SearchPageSize = 10;

        private int _currentSearchPage = 1;
        private int _totalSearchRecords;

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

        public int TotalSearchPages =>
            (int)Math.Ceiling((double)_totalSearchRecords / SearchPageSize);

        public bool IsSearchPaginationVisible =>
            IsSearching && _totalSearchRecords > SearchPageSize;

        public bool IsPreviousSearchPageEnabled =>
            CurrentSearchPage > 1;

        public bool IsNextSearchPageEnabled =>
            CurrentSearchPage < TotalSearchPages;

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
                _ = SearchExpendituresAsync();
            }
        }

        public bool IsSearching => !string.IsNullOrWhiteSpace(SearchText);


        private async Task SearchExpendituresAsync()
        {
            _searchCancellationTokenSource?.Cancel();
            _searchCancellationTokenSource?.Dispose();

            _searchCancellationTokenSource = new CancellationTokenSource();

            var cancellationToken = _searchCancellationTokenSource.Token;

            if (string.IsNullOrWhiteSpace(SearchText))
            {
                _totalSearchRecords = 0;
                CurrentSearchPage = 1;

                OnPropertyChanged(nameof(TotalSearchPages));
                OnPropertyChanged(nameof(IsSearchPaginationVisible));

                RestoreSelectedPeriodExpenditures();
                return;
            }

            try
            {
                await Task.Delay(400, cancellationToken);

                var result = await _expenditureService.SearchAsync(
                    SearchText.Trim(),
                    1,
                    SearchPageSize);

                cancellationToken.ThrowIfCancellationRequested();

                CurrentSearchPage = 1;
                _totalSearchRecords = result.TotalAmountOfRecords;

                OnPropertyChanged(nameof(TotalSearchPages));
                OnPropertyChanged(nameof(IsSearchPaginationVisible));
                OnPropertyChanged(nameof(IsNextSearchPageEnabled));

                DisplaySearchResults(result.Items);
            }
            catch (OperationCanceledException)
            {
                // A newer search has replaced this one.
            }
        }

        private async Task LoadSearchPageAsync(int page)
        {
            if (page < 1 || page > TotalSearchPages)
                return;

            if (!IsSearching)
                return;

            try
            {
                var result = await _expenditureService.SearchAsync(
                    SearchText.Trim(),
                    page,
                    SearchPageSize);

                if (SearchText.Trim().Length == 0)
                    return;

                CurrentSearchPage = page;

                DisplaySearchResults(result.Items);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Search pagination failed: {ex.Message}");
            }
        }

        private void DisplaySearchResults(
            IReadOnlyList<ExpenditureListItem> items)
        {
            Expenditures.Clear();

            foreach (var expenditure in items)
            {
                Expenditures.Add(new ExpendituresByMonthAndYear
                {
                    Id = expenditure.Id,
                    Date = expenditure.Date,
                    Summary = expenditure.Summary,
                    Amount = expenditure.Amount
                });
            }
        }

        private void RestoreSelectedPeriodExpenditures()
        {
            Expenditures.Clear();

            foreach (var expenditure in _selectedPeriodExpenditures)
                Expenditures.Add(expenditure);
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
