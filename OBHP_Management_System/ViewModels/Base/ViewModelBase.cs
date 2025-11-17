using System.ComponentModel;
using System.Runtime.CompilerServices;

// This ViewModelBase class is the foundation for all ViewModels in the application.
// It handles property change notifications so the UI automatically updates whenever a
// value changes. 
//
// By inheriting from this class, other ViewModels avoid repeating the same boilerplate
// code and stay clean, simple, and easy to maintain.

namespace OBHP_Management_System.ViewModels.Base
{
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
