using MFMFMSF.Core.Interfaces;
using MFMFMSF.Core.Models.Scripture;
using MFMFMSF.UI.Controls;
using MFMFMSF.UI.Features.Dashboard.Controls;
using MFMFMSF.UI.Features.Dashboard.ViewModels;
using MFMFMSF.UI.Features.Expenditures.Views;
using MFMFMSF.UI.Features.Meetings.Views;
using MFMFMSF.UI.Features.Reports.Views;
using MFMFMSF.UI.Navigation;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MFMFMSF.UI.Features.Dashboard.Views
{
    public partial class DashboardView : UserControl
    {
        private readonly DashboardViewModel _viewModel;
        private readonly IncomeChart _incomeChart;
        private readonly IncomeVsExpenditure _incomeVsExpenditure;
        private readonly RecentRecords _recentRecords;
        private readonly IScriptureService _scriptureService;

        private readonly INavigationService _navigationService;
        private readonly IMeetingCategoryService _meetingCategoryService;
        private readonly IMeetingService _meetingService;
        private readonly IGivingCategoryService _givingCategoryService;
        private readonly IGivingService _givingService;
        private readonly IExpenditureService _expenditureService;
        private readonly IReportService _reportService;
        private readonly CreateScriptureViewModel _createScriptureViewModel;

        private int _selectedMonth = DateTime.Now.Month;
        private int _selectedYear = DateTime.Now.Year;

        public ICommand AddMeetingCommand { get; }

        // =====================================================
        // SERVICES
        // =====================================================
        public INavigationService NavigationService => _navigationService;
        public IMeetingCategoryService MeetingCategoryService => _meetingCategoryService;
        public IMeetingService MeetingService => _meetingService;
        public IGivingCategoryService GivingCategoryService => _givingCategoryService;
        public IGivingService GivingService => _givingService;
        public IExpenditureService ExpenditureService => _expenditureService;
        public IReportService ReportService => _reportService;

        public DashboardView(INavigationService navigationService, IMeetingCategoryService meetingCategoryService, IMeetingService meetingService, 
            IGivingCategoryService givingCategoryService, IGivingService givingService, IExpenditureService expenditureService, IncomeChart incomeChart, 
            IncomeVsExpenditure incomeVsExpenditure, IReportService reportService, IScriptureService scriptureService)
        {
            InitializeComponent();

            _navigationService = navigationService;
            _meetingCategoryService = meetingCategoryService;
            _meetingService = meetingService;
            _givingCategoryService = givingCategoryService;
            _givingService = givingService;
            _expenditureService = expenditureService;
            _reportService = reportService;
            _scriptureService = scriptureService;

            DashboardQuickActions.AddMeetingClicked += DashboardQuickActions_AddMeetingClicked;
            DashboardQuickActions.AddExpenditureClicked += DashboardQuickActions_AddExpenditureClicked;
            DashboardQuickActions.GenerateReportClicked += DashboardQuickActions_GenerateReportClicked;
            DashboardTopWelcomeBar.PeriodChanged += DashboardTopWelcomeBar_PeriodChanged;

            DashboardTopWelcomeBar.AddScriptureRequested += DashboardTopWelcomeBar_AddScriptureRequested;
            DashboardTopWelcomeBar.EditScriptureRequested += DashboardTopWelcomeBar_EditScriptureRequested;
            DashboardTopWelcomeBar.DeleteScriptureRequested += DashboardTopWelcomeBar_DeleteScriptureRequested;

            _incomeChart = incomeChart;
            IncomeChartHost.Content = _incomeChart;

            _incomeVsExpenditure = incomeVsExpenditure;
            IncomeVsExpenditureHost.Content = _incomeVsExpenditure;

            _recentRecords = new RecentRecords(_givingService);
            RecentRecordsHost.Content = _recentRecords;

            _viewModel = new DashboardViewModel(_navigationService, _givingService, _expenditureService);
            DataContext = _viewModel;

            Loaded += DashboardView_Loaded;

            _createScriptureViewModel = new CreateScriptureViewModel(_scriptureService);
            CreateScriptureModal.DataContext = _createScriptureViewModel;
        }

        private void DashboardTopWelcomeBar_AddScriptureRequested(object? sender, EventArgs e)
        {
            OpenCreateScriptureModal();
        }

        private void OpenCreateScriptureModal()
        {
            _createScriptureViewModel.PrepareForCreate();
            CreateScriptureModal.Visibility = Visibility.Visible;
        }

        private void DashboardTopWelcomeBar_EditScriptureRequested(object? sender, ScriptureDTO scripture)
        {
            OpenEditScriptureModal(scripture);
        }

        private void OpenEditScriptureModal(ScriptureDTO scripture)
        {
            _createScriptureViewModel.PrepareForEdit(scripture);

            CreateScriptureModal.Visibility = Visibility.Visible;
        }

        private async void DashboardTopWelcomeBar_DeleteScriptureRequested(
            object? sender,
            ScriptureDTO scripture)
        {
            var result = MessageBox.Show(
                "Are you sure you want to delete this scripture?",
                "Delete Scripture",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                await _scriptureService.DeleteAsync(scripture.Id);

                DashboardTopWelcomeBar.SetScripture(null);

                MessageBox.Show(
                    "Scripture deleted successfully.",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to delete scripture: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void CloseScriptureModal_Click(object sender, RoutedEventArgs e)
        {
            CreateScriptureModal.Visibility = Visibility.Collapsed;

            _createScriptureViewModel.Clear();
        }

        private async void SaveScripture_Click(object sender, RoutedEventArgs e)
        {
            var success = await _createScriptureViewModel.SaveAsync();

            if (!success)
                return;

            CreateScriptureModal.Visibility = Visibility.Collapsed;

            await LoadScriptureAsync();
        }

        private async Task LoadScriptureAsync()
        {
            var exists = await _scriptureService.Exists();

            if (!exists)
            {
                DashboardTopWelcomeBar.SetScripture(null);
                return;
            }

            var scripture = await _scriptureService.GetFirstAsync();

            DashboardTopWelcomeBar.SetScripture(scripture);
        }

        private async void DashboardView_Loaded(object sender, RoutedEventArgs e)
        {
            await RefreshDashboardAsync();
            await LoadScriptureAsync();
        }

        private async Task RefreshDashboardAsync()
        {
            try
            {
                await _viewModel.LoadDashboardDataAsync();

                await _incomeChart.SetSelectedPeriodAsync(
                    _selectedMonth,
                    _selectedYear);

                await _incomeVsExpenditure.SetSelectedPeriodAsync(
                    _selectedMonth,
                    _selectedYear);

                await _recentRecords.SetSelectedPeriodAsync(
                    _selectedMonth,
                    _selectedYear);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to refresh dashboard data.\n\n{ex.Message}",
                    "Dashboard",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void DashboardQuickActions_AddMeetingClicked(object? sender, RoutedEventArgs e)
        {
            _navigationService.Navigate(new CreateMeeting(_navigationService, _meetingCategoryService, _meetingService, _givingCategoryService, _givingService));
        }

        private void DashboardQuickActions_AddExpenditureClicked(object? sender, RoutedEventArgs e)
        {
            _navigationService.Navigate(new CreateExpenditure(_navigationService, _expenditureService));
        }
        private void DashboardQuickActions_GenerateReportClicked(object? sender, RoutedEventArgs e)
        {
            _navigationService.Navigate(new CreateFinancialSummaryReport(_reportService, _navigationService));
        }

        private async void DashboardTopWelcomeBar_PeriodChanged(object? sender, PeriodChangedEventArgs e)
        {
            await _viewModel.SetSelectedPeriodAsync(e.Month, e.Year);
            await _incomeChart.SetSelectedPeriodAsync(e.Month, e.Year);
            await _incomeVsExpenditure.SetSelectedPeriodAsync(e.Month, e.Year);
            await _recentRecords.SetSelectedPeriodAsync(e.Month, e.Year);
        }
    }
}