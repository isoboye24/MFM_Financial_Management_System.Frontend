using MFMFMSF.Core.Interfaces;
using MFMFMSF.Core.Models.Givings;
using MFMFMSF.UI.Commands;
using MFMFMSF.UI.Features.Givings.Views;
using MFMFMSF.UI.Features.Offering.ViewModels;
using MFMFMSF.UI.Features.OtherIncome.ViewModels;
using MFMFMSF.UI.Navigation;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MFMFMSF.UI.Features.OtherIncome.Controls
{
    /// <summary>
    /// Interaction logic for OtherIncomeTable.xaml
    /// </summary>
    public partial class OtherIncomeTable : UserControl
    {
        public ICommand ViewGivingCommand { get; }
        public OtherIncomeTable()
        {
            InitializeComponent();

            ViewGivingCommand = new RelayCommandGeneric<GivingByMonthAndYear>(ViewGiving);
        }

        private void ViewGivingButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button ||
                button.DataContext is not GivingByMonthAndYear giving)
            {
                MessageBox.Show(
                    "Unable to identify the selected giving record.",
                    "View Giving",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            ViewGiving(giving);
        }

        // =====================================================
        // NAVIGATION SERVICE
        // =====================================================

        public INavigationService? NavigationService
        {
            get => (INavigationService?)GetValue(NavigationServiceProperty);
            set => SetValue(NavigationServiceProperty, value);
        }

        public static readonly DependencyProperty NavigationServiceProperty =
            DependencyProperty.Register(
                nameof(NavigationService),
                typeof(INavigationService),
                typeof(OtherIncomeTable),
                new PropertyMetadata(null));


        // =====================================================
        // GIVING SERVICE
        // =====================================================

        public IGivingService? GivingService
        {
            get => (IGivingService?)GetValue(GivingServiceProperty);
            set => SetValue(GivingServiceProperty, value);
        }

        public static readonly DependencyProperty GivingServiceProperty =
            DependencyProperty.Register(
                nameof(GivingService),
                typeof(IGivingService),
                typeof(OtherIncomeTable),
                new PropertyMetadata(null));


        // =====================================================
        // GIVING CATEGORY SERVICE
        // =====================================================

        public IGivingCategoryService? GivingCategoryService
        {
            get => (IGivingCategoryService?)GetValue(GivingCategoryServiceProperty);
            set => SetValue(GivingCategoryServiceProperty, value);
        }

        public static readonly DependencyProperty GivingCategoryServiceProperty =
            DependencyProperty.Register(
                nameof(GivingCategoryService),
                typeof(IGivingCategoryService),
                typeof(OtherIncomeTable),
                new PropertyMetadata(null));



        private void ClearSearchButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            SearchTextBox.Focus();
        }

        private async void PreviousPageButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is OtherIncomeViewModel viewModel)
            {
                await viewModel.GoToPreviousPageAsync();
            }
        }

        private async void NextPageButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is OtherIncomeViewModel viewModel)
            {
                await viewModel.GoToNextPageAsync();
            }
        }



        // =====================================================
        // ACTIONS
        // =====================================================

        private void ViewGiving(GivingByMonthAndYear giving)
        {
            if (NavigationService == null || GivingService == null || GivingCategoryService == null)
            {
                MessageBox.Show(
                    "Navigation services are not configured.",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }

            NavigationService.Navigate(new ViewSingleGiving(giving.Id, NavigationService, GivingCategoryService, GivingService));
        }
    }
}
