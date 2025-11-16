using System.Windows.Input;

namespace OBHP_Management_System.Commands
{
    public class RelayCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        private readonly Action<object?> _execute;
        private readonly Predicate<object?>? _canExecute;

        // Your existing constructor
        public RelayCommand(Action<object?> executeMethod, Predicate<object?>? canExecuteMethod = null)
        {
            _execute = executeMethod ?? throw new ArgumentNullException(nameof(executeMethod));
            _canExecute = canExecuteMethod;
        }

        // New constructor for parameterless actions
        public RelayCommand(Action executeMethod, Func<bool>? canExecuteMethod = null)
        {
            if (executeMethod == null) throw new ArgumentNullException(nameof(executeMethod));
            
            _execute = _ => executeMethod();
            _canExecute = canExecuteMethod != null ? _ => canExecuteMethod() : null;
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecute?.Invoke(parameter) ?? true;
        }

        public void Execute(object? parameter)
        {
            _execute(parameter);
        }

        public void RaiseCanExecuteChanged()
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }
}