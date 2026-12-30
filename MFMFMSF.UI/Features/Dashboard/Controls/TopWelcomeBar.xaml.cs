using MFMFMSF.Core.Models.Scripture;
using MFMFMSF.UI.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MFMFMSF.UI.Features.Dashboard.Controls
{
    public partial class TopWelcomeBar : UserControl
    {
        public event EventHandler<PeriodChangedEventArgs>? PeriodChanged;

        public event EventHandler? AddScriptureRequested;

        public event EventHandler<ScriptureDTO>? EditScriptureRequested;

        public event EventHandler<ScriptureDTO>? DeleteScriptureRequested;

        private ScriptureDTO? _scripture;

        public TopWelcomeBar()
        {
            InitializeComponent();
        }

        private void MonthYearPicker_PeriodChanged(
            object? sender,
            PeriodChangedEventArgs e)
        {
            PeriodChanged?.Invoke(this, e);
        }

        public void SetScripture(ScriptureDTO? scripture)
        {
            _scripture = scripture;

            bool hasScripture = _scripture is not null;

            ScriptureContainer.Visibility = hasScripture
                ? Visibility.Visible
                : Visibility.Collapsed;

            AddScriptureButton.Visibility = hasScripture
                ? Visibility.Collapsed
                : Visibility.Visible;

            ScriptureActions.Visibility = Visibility.Collapsed;

            if (hasScripture)
            {
                ScriptureTextBlock.Text =
                    $"{_scripture!.ScriptureText} – {_scripture.ScriptureReference}";
            }
        }

        private void ScriptureContainer_MouseEnter(
            object sender,
            MouseEventArgs e)
        {
            if (_scripture is not null)
                ScriptureActions.Visibility = Visibility.Visible;
        }

        private void ScriptureContainer_MouseLeave(
            object sender,
            MouseEventArgs e)
        {
            ScriptureActions.Visibility = Visibility.Collapsed;
        }

        private void AddScripture_Click(
            object sender,
            RoutedEventArgs e)
        {
            AddScriptureRequested?.Invoke(this, EventArgs.Empty);
        }

        private void EditScripture_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_scripture is not null)
                EditScriptureRequested?.Invoke(this, _scripture);
        }

        private void DeleteScripture_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_scripture is not null)
                DeleteScriptureRequested?.Invoke(this, _scripture);
        }
    }
}