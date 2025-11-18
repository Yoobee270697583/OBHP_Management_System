using OBHP_Management_System.Commands;
using OBHP_Management_System.Models;
using OBHP_Management_System.Services;
using OBHP_Management_System.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace OBHP_Management_System.ViewModels
{
    public class BookingWindowViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;
        private readonly Visitor _currentVisitor;
        private readonly Window _window;
        private Event? _selectedEvent;
        private int _numberOfTickets = 1;
        private bool _canChangeEvent = true;
        private bool _isLoading = false;
        private bool _hasExistingBooking = false;

        public BookingWindowViewModel(Window window, Visitor currentVisitor, Event? preSelectedEvent = null)
        {
            _window = window;
            _currentVisitor = currentVisitor;
            _databaseService = ServiceLocator.Instance.GetService<DatabaseService>();

            AvailableEvents = new ObservableCollection<Event>();

            InitializeCommands();
            _ = LoadEventsAsync(preSelectedEvent);
        }

        // ==================== PROPERTIES ====================

        public ObservableCollection<Event> AvailableEvents { get; }

        public Event? SelectedEvent
        {
            get => _selectedEvent;
            set
            {
                if (SetProperty(ref _selectedEvent, value))
                {
                    OnPropertyChanged(nameof(HasSelectedEvent));
                    OnPropertyChanged(nameof(TotalPrice));
                    OnPropertyChanged(nameof(AvailabilityColor));
                    NumberOfTickets = 1; // Reset tickets when event changes

                    // Check for existing booking when event changes
                    _ = CheckExistingBookingAsync();
                }
            }
        }

        public int NumberOfTickets
        {
            get => _numberOfTickets;
            set
            {
                if (SetProperty(ref _numberOfTickets, value))
                {
                    OnPropertyChanged(nameof(TotalPrice));
                }
            }
        }

        public bool CanChangeEvent
        {
            get => _canChangeEvent;
            set => SetProperty(ref _canChangeEvent, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }


        public bool HasExistingBooking
        {
            get => _hasExistingBooking;
            private set => SetProperty(ref _hasExistingBooking, value);
        }

        public bool HasSelectedEvent => SelectedEvent != null;
        public decimal TotalPrice => SelectedEvent != null ? SelectedEvent.Price * NumberOfTickets : 0m;

        public Brush AvailabilityColor => SelectedEvent switch
        {
            null => Brushes.Gray,
            { AvailableSpots: <= 5 } => Brushes.Red,
            { AvailableSpots: <= 20 } => Brushes.Orange,
            _ => Brushes.Green
        };

        // ==================== COMMANDS ====================

        public ICommand IncreaseTicketsCommand { get; private set; } = null!;
        public ICommand DecreaseTicketsCommand { get; private set; } = null!;
        public ICommand ConfirmBookingCommand { get; private set; } = null!;
        public ICommand CancelCommand { get; private set; } = null!;

        private void InitializeCommands()
        {
            IncreaseTicketsCommand = new RelayCommand(
                executeMethod: param => IncreaseTickets(),
                CanExecuteMethod: param => CanIncreaseTickets()
            );

            DecreaseTicketsCommand = new RelayCommand(
                executeMethod: param => DecreaseTickets(),
                CanExecuteMethod: param => NumberOfTickets > 1
            );

            ConfirmBookingCommand = new RelayCommand(
                executeMethod: async param => await ConfirmBookingAsync(),
                CanExecuteMethod: param => CanConfirmBooking()
            );

            CancelCommand = new RelayCommand(
                executeMethod: param => _window.DialogResult = false,
                CanExecuteMethod: param => true
            );
        }

        // ==================== METHODS ====================

        private async Task LoadEventsAsync(Event? preSelectedEvent)
        {
            try
            {
                var events = await _databaseService.Events.GetUpcomingEventsAsync();

                AvailableEvents.Clear();
                foreach (var evt in events.Where(e => !e.IsFull))
                {
                    AvailableEvents.Add(evt);
                }

                if (preSelectedEvent != null)
                {
                    // Find the event in the loaded list to ensure it's up-to-date
                    var matchingEvent = AvailableEvents.FirstOrDefault(e => e.Id == preSelectedEvent.Id);
                    SelectedEvent = matchingEvent ?? preSelectedEvent;
                    CanChangeEvent = false;
                }
                else if (AvailableEvents.Any())
                {
                    SelectedEvent = AvailableEvents.First();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 Error loading events: {ex.Message}");
                MessageBox.Show($"Error loading events: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private async Task CheckExistingBookingAsync()
        {
            if (SelectedEvent == null)
            {
                HasExistingBooking = false;
                return;
            }

            try
            {
                HasExistingBooking = await _databaseService.Bookings.HasActiveBookingAsync(
                    _currentVisitor.Id,
                    SelectedEvent.Id);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 Error checking existing booking: {ex.Message}");
                HasExistingBooking = false;
            }
        }

        private void IncreaseTickets()
        {
            if (SelectedEvent != null && NumberOfTickets < SelectedEvent.AvailableSpots)
            {
                NumberOfTickets++;
            }
        }

        private void DecreaseTickets()
        {
            if (NumberOfTickets > 1)
            {
                NumberOfTickets--;
            }
        }

        private bool CanIncreaseTickets()
        {
            return SelectedEvent != null && NumberOfTickets < SelectedEvent.AvailableSpots;
        }

        private bool CanConfirmBooking()
        {
            return SelectedEvent != null &&
                   NumberOfTickets > 0 &&
                   NumberOfTickets <= SelectedEvent.AvailableSpots &&
                   !IsLoading &&
                   !HasExistingBooking;
        }

        private async Task ConfirmBookingAsync()
        {
            if (SelectedEvent == null) return;

            try
            {
                IsLoading = true;

                // Does the visitor already have an active booking for this event?
                var hasExistingBooking = await _databaseService.Bookings.HasActiveBookingAsync(
                    _currentVisitor.Id,
                    SelectedEvent.Id);

                if (hasExistingBooking)
                {
                    MessageBox.Show(
                        $"You already have an active booking for '{SelectedEvent.Title}'.\n\n" +
                        $"Please cancel your existing booking before creating a new one.",
                        "Duplicate Booking",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                // Check if there are enough available spots
                if (NumberOfTickets > SelectedEvent.AvailableSpots)
                {
                    MessageBox.Show(
                        $"Sorry, only {SelectedEvent.AvailableSpots} spots remaining.\n\n" +
                        $"Please reduce the number of tickets.",
                        "Insufficient Availability",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                var booking = new Booking
                {
                    VisitorId = _currentVisitor.Id,
                    EventId = SelectedEvent.Id,
                    BookingDate = DateTime.Now,
                    NumberOfTickets = NumberOfTickets,
                    TotalPrice = TotalPrice,
                    Status = "Confirmed"
                };

                await _databaseService.Bookings.AddAsync(booking);

                // Update event booking count
                SelectedEvent.CurrentBookings += NumberOfTickets;
                await _databaseService.Events.UpdateBookingCountAsync(SelectedEvent.Id, SelectedEvent.CurrentBookings);

                MessageBox.Show(
                    $"Successfully booked {NumberOfTickets} ticket(s) for {SelectedEvent.Title}!\n\n" +
                    $"Total: ${TotalPrice:F2}",
                    "Booking Confirmed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                _window.DialogResult = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 Booking failed: {ex.Message}");
                MessageBox.Show($"Booking failed: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}