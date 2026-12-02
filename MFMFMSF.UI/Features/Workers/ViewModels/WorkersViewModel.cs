using MFMFMSF.Core.Interfaces;
using MFMFMSF.Core.Models.Expenditures;
using MFMFMSF.Core.Models.Workers;
using MFMFMSF.Infrastructure.Service;
using MFMFMSF.UI.Commands;
using MFMFMSF.UI.Features.Workers.Views;
using MFMFMSF.UI.Navigation;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MFMFMSF.UI.Features.Workers.ViewModels
{
    public class WorkersViewModel : INotifyPropertyChanged
    {
        private readonly INavigationService _navigationService;
        private readonly IPositionService _positionService;
        private readonly IWorkerService _workerService;
        private readonly IGenderService _genderService;
        private readonly IWorkerNoteService _workerNoteService;

        public ObservableCollection<WorkersListItem> Workers { get; } = new();

        private TotalMemberStatistics _worker = new();

        public TotalMemberStatistics Worker
        {
            get => _worker;
            private set
            {
                _worker = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddWorkerCommand { get; }
        public ICommand PreviousSearchPageCommand { get; }
        public ICommand NextSearchPageCommand { get; }

        // =====================================================
        // SERVICES
        // =====================================================

        public INavigationService NavigationService => _navigationService;
        public IPositionService PositionService => _positionService;
        public IWorkerService WorkerService => _workerService;
        public IGenderService GenderService => _genderService;
        public IWorkerNoteService WorkerNoteService => _workerNoteService;

        public WorkersViewModel(
            INavigationService navigationService,
            IPositionService positionService,
            IWorkerService workerService,
            IGenderService genderService,
            IWorkerNoteService workerNoteService)
        {
            _navigationService = navigationService;
            _positionService = positionService;
            _workerService = workerService;
            _genderService = genderService;
            _workerNoteService = workerNoteService;

            AddWorkerCommand = new RelayCommand(_ => AddWorker());
            PreviousSearchPageCommand = new RelayCommand(parameter => _ = LoadSearchPageAsync(CurrentSearchPage - 1));
            NextSearchPageCommand = new RelayCommand(parameter => _ = LoadSearchPageAsync(CurrentSearchPage + 1));
        }

        private void AddWorker()
        {
            _navigationService.Navigate(
                new CreateWorker(
                    _navigationService,
                    _positionService,
                    _workerService,
                    _genderService,
                    _workerNoteService));
        }

        public async Task LoadWorkersAsync()
        {
            var workers = await _workerService.GetAllAsync();

            Workers.Clear();
            _selectedPeriodWorkers.Clear();
            _selectedPeriodWorkers.AddRange(workers);

            foreach (var worker in workers)
            {
                Workers.Add(worker);
            }

            Worker = await _workerService.GetTotalStatisticsAsync();
        }


        // =====================================================
        // SEARCH MACHINE
        // =====================================================

        private readonly List<WorkersListItem> _selectedPeriodWorkers = new();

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
                _ = SearchWorkersAsync();
            }
        }

        public bool IsSearching => !string.IsNullOrWhiteSpace(SearchText);


        private async Task SearchWorkersAsync()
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

                RestoreSelectedPeriodWorkers();
                return;
            }

            try
            {
                await Task.Delay(400, cancellationToken);

                var result = await _workerService.SearchAsync(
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
                var result = await _workerService.SearchAsync(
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

        private void DisplaySearchResults(IReadOnlyList<WorkersListItem> items)
        {
            Workers.Clear();

            foreach (var worker in items)
            {
                Workers.Add(new WorkersListItem
                {
                    Id = worker.Id,
                    FirstName = worker.FirstName,
                    LastName = worker.LastName,
                    Address = worker.Address,
                    PhoneNumber = worker.PhoneNumber,
                    PositionName = worker.PositionName,
                    GenderName = worker.GenderName,
                    Email = worker.Email,
                    CreatedAt = worker.CreatedAt
                });
            }
        }

        private void RestoreSelectedPeriodWorkers()
        {
            Workers.Clear();

            foreach (var worker in _selectedPeriodWorkers)
                Workers.Add(worker);
        }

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
