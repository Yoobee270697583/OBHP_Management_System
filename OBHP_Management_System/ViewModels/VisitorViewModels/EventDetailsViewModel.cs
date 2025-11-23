using OBHP_Management_System.Commands;
using OBHP_Management_System.Models;
using OBHP_Management_System.Services;
using OBHP_Management_System.ViewModels.Base;
using OBHP_Management_System.Views.VisitorDash;
using System.Windows;
using System.Windows.Input;

namespace OBHP_Management_System.ViewModels.VisitorViewModels
{
    public class EventDetailsViewModel : ViewModelBase
    {
        private readonly Window _window;
        private readonly Event _event;
        private readonly Visitor? _currentVisitor;
        private readonly DatabaseService _databaseService;

        public EventDetailsViewModel(Window window, Event eventToDisplay, Visitor? currentVisitor)
        {
            _window = window;
            _event = eventToDisplay;
            _currentVisitor = currentVisitor;
            _databaseService = ServiceLocator.Instance.GetService<DatabaseService>();

            InitializeCommands();
        }

        // ==================== PROPERTIES ====================

        public string EventTitle => _event.Title;
        public string Description => _event.Description;
        public string FormattedDate => _event.FormattedDate;
        public DateTime EventDate => _event.EventDate;
        public TimeSpan Duration => _event.Duration;
        public int MaxCapacity => _event.MaxCapacity;
        public int CurrentBookings => _event.CurrentBookings;
        public int AvailableSpots => _event.AvailableSpots;
        public decimal Price => _event.Price;
        public bool IsFull => _event.IsFull;
        public string? EventImage => _event.SafeImage;
        public bool HasImage => !string.IsNullOrEmpty(_event.Image);

        public string DurationText
        {
            get
            {
                var hours = (int)Duration.TotalHours;
                var minutes = Duration.Minutes;

                if (hours > 0 && minutes > 0)
                    return $"{hours}h {minutes}m";
                else if (hours > 0)
                    return $"{hours} hour{(hours > 1 ? "s" : "")}";
                else
                    return $"{minutes} minutes";
            }
        }

        public string StatusText
        {
            get
            {
                if (IsFull)
                    return "🔴 Event Full - No Spots Available";
                else if (AvailableSpots <= 5)
                    return $"⚠️ Only {AvailableSpots} spots remaining!";
                else if (AvailableSpots <= 20)
                    return $"🟡 {AvailableSpots} spots available";
                else
                    return $"✅ {AvailableSpots} spots available";
            }
        }

        public bool CanBook => !IsFull && _currentVisitor != null;

        // ==================== COMMANDS ====================

        public ICommand BookEventCommand { get; private set; } = null!;
        public ICommand CloseCommand { get; private set; } = null!;

        private void InitializeCommands()
        {
            BookEventCommand = new RelayCommand(
                executeMethod: param => BookEvent(),
                CanExecuteMethod: param => CanBook
            );

            CloseCommand = new RelayCommand(
                executeMethod: param => _window.Close(),
                CanExecuteMethod: param => true
            );
        }

        // ==================== METHODS ====================

        private void BookEvent()
        {
            if (_currentVisitor == null)
            {
                MessageBox.Show(
                    "Please log in to book this event.",
                    "Login Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            // Close details window
            _window.Close();

            // Open booking window with this event pre-selected
            var bookingWindow = new BookingWindowView(_currentVisitor, _event)
            {
                Owner = Application.Current.Windows
                    .OfType<Window>()
                    .FirstOrDefault(w => w.IsActive)
            };

            bookingWindow.ShowDialog();
        }
    }
}