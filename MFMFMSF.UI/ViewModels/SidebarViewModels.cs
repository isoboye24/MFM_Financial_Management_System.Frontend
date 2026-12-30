using MFMFMSF.Core.Interfaces;
using MFMFMSF.UI.Commands;
using MFMFMSF.UI.Features.Dashboard.Controls;
using MFMFMSF.UI.Features.Dashboard.Views;
using MFMFMSF.UI.Features.Expenditures.Views;
using MFMFMSF.UI.Features.Meetings.Views;
using MFMFMSF.UI.Features.Offering.Views;
using MFMFMSF.UI.Features.OtherIncome.Views;
using MFMFMSF.UI.Features.Projects.Views;
using MFMFMSF.UI.Features.Reports.Views;
using MFMFMSF.UI.Features.Seeds.Views;
using MFMFMSF.UI.Features.Settings.Views;
using MFMFMSF.UI.Features.Tithes.Views;
using MFMFMSF.UI.Features.Workers.Views;
using MFMFMSF.UI.Navigation;
using System.Windows.Input;

namespace MFMFMSF.UI.Features.Dashboard.ViewModels
{
    public class SidebarViewModel
    {
        private readonly INavigationService _navigation;
        private readonly IMeetingCategoryService _meetingCategoryService;
        private readonly IMeetingService _meetingService;
        private readonly IGivingCategoryService _givingCategoryService;
        private readonly IGivingService _givingService;
        private readonly IExpenditureService _expenditureService;
        private readonly IReportService _reportService;
        private readonly IPositionService _positionService;
        private readonly IWorkerService _workerService;
        private readonly IGenderService _genderService;
        private readonly IWorkerNoteService _workerNoteService;
        private readonly IScriptureService _scriptureService;

        public ICommand NavigateDashboardCommand { get; }
        public ICommand NavigateMeetingsCommand { get; }
        public ICommand NavigateOfferingsCommand { get; }
        public ICommand NavigateTithesCommand { get; }
        public ICommand NavigateSeedsCommand { get; }
        public ICommand NavigateOtherIncomeCommand { get; }
        public ICommand NavigateExpendituresCommand { get; }
        public ICommand NavigateProjectsCommand { get; }
        public ICommand NavigateWorkersCommand { get; }
        public ICommand NavigateReportsCommand { get; }
        public ICommand NavigateSettingsCommand { get; }


        public SidebarViewModel(INavigationService navigation, IMeetingCategoryService meetingCategoryService, IMeetingService meetingService, 
            IGivingCategoryService givingCategoryService, IGivingService givingService, IExpenditureService expenditureService, IReportService reportService, IncomeChart incomeChart,
            IncomeVsExpenditure incomeVsExpenditure, IPositionService positionService, IWorkerService workerService, IGenderService genderService, 
            IWorkerNoteService workerNoteService, IScriptureService scriptureService)
        {
            _navigation = navigation;
            _meetingCategoryService = meetingCategoryService;
            _meetingService = meetingService;
            _givingCategoryService = givingCategoryService;
            _reportService = reportService;
            _givingService = givingService;
            _expenditureService = expenditureService;
            _positionService = positionService;
            _workerService = workerService;
            _genderService = genderService;
            _workerNoteService = workerNoteService;
            _scriptureService = scriptureService;

            NavigateDashboardCommand = new RelayCommand(_ =>  _navigation.Navigate(new DashboardView(_navigation, _meetingCategoryService, _meetingService, 
                _givingCategoryService, _givingService, _expenditureService, incomeChart, incomeVsExpenditure, _reportService, _scriptureService)));

            NavigateMeetingsCommand = new RelayCommand(_ =>  _navigation.Navigate(new MeetingsView(_navigation, _meetingCategoryService, _meetingService, 
                _givingCategoryService, _givingService, _expenditureService)));
            
            NavigateOfferingsCommand = new RelayCommand(_ =>  _navigation.Navigate(new OfferingView(_navigation, _givingService, _expenditureService, givingCategoryService)));

            NavigateTithesCommand = new RelayCommand(_ =>  _navigation.Navigate(new TithesView(_navigation, _givingService, _expenditureService, givingCategoryService)));

            NavigateSeedsCommand = new RelayCommand(_ =>  _navigation.Navigate(new SeedsView(_navigation, _givingService, _expenditureService, givingCategoryService)));

            NavigateOtherIncomeCommand = new RelayCommand(_ =>  _navigation.Navigate(new OtherIncomeView(_navigation, _givingService, _expenditureService, givingCategoryService)));

            NavigateExpendituresCommand = new RelayCommand(_ =>  _navigation.Navigate(new ExpendituresView(_navigation, _givingService, _expenditureService)));

            NavigateProjectsCommand = new RelayCommand(_ =>  _navigation.Navigate(new ProjectsView()));

            NavigateWorkersCommand = new RelayCommand(_ =>  _navigation.Navigate(new WorkersView(_navigation, _positionService, _workerService, _genderService, _workerNoteService)));

            NavigateReportsCommand = new RelayCommand(_ =>  _navigation.Navigate(new ReportsView(_navigation, _givingService, _expenditureService, _reportService)));

            NavigateSettingsCommand = new RelayCommand(_ =>  _navigation.Navigate(new SettingsView()));
        }
    }
}