using MFMFMSF.Core.Interfaces;
using MFMFMSF.Core.Models.Scripture;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace MFMFMSF.UI.Features.Dashboard.ViewModels
{
    public class CreateScriptureViewModel : INotifyPropertyChanged
    {
        private readonly IScriptureService _scriptureService;

        private string _scriptureText = string.Empty;
        private string _scriptureReference = string.Empty;
        private bool _isSaving;
        private bool _isEditMode;
        private Guid? _scriptureId;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string ScriptureText
        {
            get => _scriptureText;
            set
            {
                _scriptureText = value;
                OnPropertyChanged();
            }
        }

        public string ScriptureReference
        {
            get => _scriptureReference;
            set
            {
                _scriptureReference = value;
                OnPropertyChanged();
            }
        }

        public bool IsSaving
        {
            get => _isSaving;
            private set
            {
                _isSaving = value;
                OnPropertyChanged();
            }
        }

        public bool IsEditMode
        {
            get => _isEditMode;
            private set
            {
                _isEditMode = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ModalTitle));
                OnPropertyChanged(nameof(SaveButtonText));
            }
        }

        public string ModalTitle =>
            IsEditMode ? "Edit Scripture" : "Add Scripture";

        public string SaveButtonText =>
            IsEditMode ? "Update Scripture" : "Save Scripture";

        public CreateScriptureViewModel(IScriptureService scriptureService)
        {
            _scriptureService = scriptureService;
        }

        // ==========================================
        // CREATE MODE
        // ==========================================
        public void PrepareForCreate()
        {
            Clear();

            IsEditMode = false;
            _scriptureId = null;
        }

        // ==========================================
        // EDIT MODE
        // ==========================================
        public void PrepareForEdit(ScriptureDTO scripture)
        {
            ArgumentNullException.ThrowIfNull(scripture);

            _scriptureId = scripture.Id;

            ScriptureText = scripture.ScriptureText;
            ScriptureReference = scripture.ScriptureReference;

            IsEditMode = true;
        }

        // ==========================================
        // SAVE / UPDATE
        // ==========================================
        public async Task<bool> SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(ScriptureText))
            {
                MessageBox.Show(
                    "Scripture text is required.",
                    "Validation",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return false;
            }

            if (string.IsNullOrWhiteSpace(ScriptureReference))
            {
                MessageBox.Show(
                    "Scripture reference is required.",
                    "Validation",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return false;
            }

            if (IsSaving)
                return false;

            try
            {
                IsSaving = true;

                if (IsEditMode)
                {
                    if (_scriptureId is null)
                    {
                        MessageBox.Show(
                            "The scripture ID is missing.",
                            "Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);

                        return false;
                    }

                    var updateRequest = new UpdateScriptureRequest
                    {
                        ScriptureText = ScriptureText.Trim(),
                        ScriptureReference = ScriptureReference.Trim()
                    };

                    await _scriptureService.UpdateAsync(
                        _scriptureId.Value,
                        updateRequest);
                }
                else
                {
                    // Check for an existing scripture only during creation.
                    if (await _scriptureService.Exists())
                    {
                        MessageBox.Show(
                            "A scripture already exists. Please refresh the dashboard.",
                            "Duplicate Scripture",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);

                        return false;
                    }

                    var createRequest = new CreateScriptureRequest
                    {
                        ScriptureText = ScriptureText.Trim(),
                        ScriptureReference = ScriptureReference.Trim()
                    };

                    await _scriptureService.CreateAsync(createRequest);
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to {(IsEditMode ? "update" : "save")} scripture:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return false;
            }
            finally
            {
                IsSaving = false;
            }
        }

        // ==========================================
        // CLEAR FORM
        // ==========================================
        public void Clear()
        {
            ScriptureText = string.Empty;
            ScriptureReference = string.Empty;
            _scriptureId = null;

            IsEditMode = false;
        }

        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
