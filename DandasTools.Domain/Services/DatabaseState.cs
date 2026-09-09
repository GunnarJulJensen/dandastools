namespace DandasTools.Core.Services
{

    public class DatabaseState
    {
        private string? _selectedDatabasePath;

        public string? SelectedDatabasePath
        {
            get => _selectedDatabasePath;
            set
            {
                if (_selectedDatabasePath != value)
                {
                    _selectedDatabasePath = value;
                    NotifyStateChanged();
                }
            }
        }

        public bool HasSelectedDatabase => !string.IsNullOrEmpty(SelectedDatabasePath);

        // Standard C# event uden afhængigheder til UI-frameworks
        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}