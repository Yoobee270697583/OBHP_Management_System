using OBHP_Management_System.Commands;
using OBHP_Management_System.Models;
using OBHP_Management_System.Services;
using OBHP_Management_System.ViewModels.Base;
using OBHP_Management_System.Views.VisitorDash.Content;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace OBHP_Management_System.ViewModels
{
    public class VisitorDashViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;
        private Visitor? _currentVisitor;
        private object? _currentContent;
        private bool _isLoading = false;
        private string _searchText = string.Empty;


        // ==================== CONSTRUCTOR ====================
        public VisitorDashViewModel(Visitor? loggedInVisitor = null)
        {
            _databaseService = ServiceLocator.Instance.GetService<DatabaseService>();
            _currentVisitor = loggedInVisitor;

            InitializeCollections();
            InitializeCommands();

            _ = LoadDataAsync();

            NavigateToHome();
        }

        // ==================== PROPERTIES ====================
        public Visitor? CurrentVisitor
        {
            get => _currentVisitor;
            set
            {
                SetProperty(ref _currentVisitor, value);
                OnPropertyChanged(nameof(WelcomeMessage));
            }
        }

        public object? CurrentContent
        {
            get => _currentContent;
            set => SetProperty(ref _currentContent, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        // ✅ Add SearchText property
        public string SearchText
        {
            get => _searchText;
            set
            {
                SetProperty(ref _searchText, value);
                FilterEvents();  // Auto-filter when text changes
            }
        }

        // Computed Properties
        public string CurrentDate => DateTime.Now.ToString("dddd, MMMM dd, yyyy");
        public string WelcomeMessage => CurrentVisitor != null
            ? $"Welcome back, {CurrentVisitor.FirstName}!"
            : "Welcome!";

        public int TotalEvents => AllEvents?.Count ?? 0;
        public int AvailableEvents => AllEvents?.Count(e => e.AvailableSpots > 0) ?? 0;
        public bool HasNoBookings => AllBookingItems?.Count == 0;

        // ==================== OBSERVABLE COLLECTIONS ====================
        public ObservableCollection<Event> FeaturedEvents { get; set; } = new();
        public ObservableCollection<Event> AllEvents { get; set; } = new();
        public ObservableCollection<Event> FilteredEvents { get; set; } = new();
        public ObservableCollection<Booking> MyBookings { get; set; } = new();
        public ObservableCollection<Attraction> PopularAttractions { get; set; } = new();
        public ObservableCollection<BookingItem> AllBookingItems { get; set; } = new();

        // ==================== COMMANDS ====================
        public ICommand RegisterForVisitCommand { get; private set; } = null!;
        public ICommand ViewEventsCommand { get; private set; } = null!;
        public ICommand ViewParkInfoCommand { get; private set; } = null!;
        public ICommand HomeCommand { get; private set; } = null!;
        public ICommand EventsCommand { get; private set; } = null!;
        public ICommand InfoCommand { get; private set; } = null!;
        public ICommand MyBookingsCommand { get; private set; } = null!;
        public ICommand BookEventCommand { get; private set; } = null!;
        public ICommand BookVisitCommand { get; private set; } = null!;
        public ICommand ViewMyBookingsCommand { get; private set; } = null!;
        public ICommand FilterEventsCommand { get; private set; } = null!;
        public ICommand LogoutCommand { get; private set; } = null!;
        public ICommand CancelBookingItemCommand { get; private set; } = null!;
        public ICommand ViewEventDetailsCommand { get; private set; } = null!;
        public ICommand ViewAttractionDetailsCommand { get; private set; } = null!;


        // ==================== INITIALIZATION ====================
        private void InitializeCollections()
        {
            AllEvents = new ObservableCollection<Event>();
            FeaturedEvents = new ObservableCollection<Event>();
            FilteredEvents = new ObservableCollection<Event>();
            MyBookings = new ObservableCollection<Booking>();
            AllBookingItems = new ObservableCollection<BookingItem>();
            PopularAttractions = new ObservableCollection<Attraction>();
        }

        private void InitializeCommands()
        {
            // Quick Action Commands
            RegisterForVisitCommand = new RelayCommand(
                executeMethod: param => RegisterForVisit(),
                CanExecuteMethod: param => !IsLoading
            );

            ViewEventsCommand = new RelayCommand(
                executeMethod: param => NavigateToEvents(),
                CanExecuteMethod: param => true
            );

            ViewParkInfoCommand = new RelayCommand(
                executeMethod: param => NavigateToInfo(),
                CanExecuteMethod: param => true
            );

            // Navigation Commands
            HomeCommand = new RelayCommand(
                executeMethod: param => NavigateToHome(),
                CanExecuteMethod: param => true
            );

            EventsCommand = new RelayCommand(
                executeMethod: param => NavigateToEvents(),
                CanExecuteMethod: param => true
            );

            InfoCommand = new RelayCommand(
                executeMethod: param => NavigateToInfo(),
                CanExecuteMethod: param => true
            );

            MyBookingsCommand = new RelayCommand(
                executeMethod: param => NavigateToMyBookings(),
                CanExecuteMethod: param => CurrentVisitor != null
            );

            LogoutCommand = new RelayCommand(
                executeMethod: param => Logout(),
                CanExecuteMethod: param => CurrentVisitor != null
            );

            // Booking Commands
            BookEventCommand = new RelayCommand(
                executeMethod: async param => await BookEventAsync(param),
                CanExecuteMethod: param => true
            );

            BookVisitCommand = new RelayCommand(
                executeMethod: async param => await BookVisitAsync(),
                CanExecuteMethod: param => CurrentVisitor != null && !IsLoading
            );

            ViewMyBookingsCommand = new RelayCommand(
                executeMethod: param => NavigateToMyBookings(),
                CanExecuteMethod: param => CurrentVisitor != null
            );

            CancelBookingItemCommand = new RelayCommand(
                executeMethod: async param => await CancelBookingItemAsync(param),
                CanExecuteMethod: param => param is BookingItem && !IsLoading
            );

            // More Details

            ViewEventDetailsCommand = new RelayCommand(
                executeMethod: param => ViewEventDetails(param),
                CanExecuteMethod: param => param is Event
            );

            ViewAttractionDetailsCommand = new RelayCommand(
                executeMethod: param => ViewAttractionDetails(param),
                CanExecuteMethod: param => param is Attraction
            );
        }

        // ==================== DATA LOADING ====================
        private async Task LoadDataAsync()
        {
            try
            {
                IsLoading = true;

                var events = await _databaseService.Events.GetAllAsync();
                AllEvents.Clear();
                foreach (var evt in events)
                {
                    AllEvents.Add(evt);
                }

                LoadFeaturedEvents();
                FilterEvents();  // Initialize filtered events

                var attractions = await _databaseService.Attractions.GetAllAsync();
                PopularAttractions.Clear();
                foreach (var attraction in attractions)
                {
                    PopularAttractions.Add(attraction);
                }

                if (CurrentVisitor != null)
                {
                    await LoadMyBookingsAsync();
                }

                OnPropertyChanged(nameof(TotalEvents));
                OnPropertyChanged(nameof(AvailableEvents));

                System.Diagnostics.Debug.WriteLine($"✅ Data loaded - Events: {AllEvents.Count}, Bookings: {MyBookings.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 Failed to load data: {ex.Message}");
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void LoadFeaturedEvents()
        {
            var featuredEvents = AllEvents
                .Where(e => !string.IsNullOrEmpty(e.Image))
                .OrderBy(e => e.EventDate)
                .Take(3)
                .ToList();

            FeaturedEvents.Clear();
            foreach (var evt in featuredEvents)
            {
                FeaturedEvents.Add(evt);
            }
        }

        // ✅ Add FilterEvents method
        private void FilterEvents()
        {
            FilteredEvents.Clear();

            var filtered = string.IsNullOrWhiteSpace(SearchText)
                ? AllEvents
                : AllEvents.Where(e =>
                    e.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    (e.Description?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false));

            foreach (var evt in filtered)
            {
                FilteredEvents.Add(evt);
            }
        }

        private async Task LoadMyBookingsAsync()
        {
            if (CurrentVisitor == null) return;

            try
            {
                System.Diagnostics.Debug.WriteLine($"📥 Loading bookings and visits for visitor {CurrentVisitor.Id}...");

                // Load event bookings
                var bookings = await _databaseService.Bookings.GetBookingsByVisitorIdAsync(CurrentVisitor.Id);

                // Load park visits
                var visits = await _databaseService.Visits.GetVisitsByVisitorIdAsync(CurrentVisitor.Id);

                // Clear and populate the unified collection
                AllBookingItems.Clear();

                // Add event bookings
                foreach (var booking in bookings)
                {
                    AllBookingItems.Add(BookingItem.FromBooking(booking));
                }

                // Add park visits
                foreach (var visit in visits)
                {
                    AllBookingItems.Add(BookingItem.FromVisit(visit));
                }

                // Sort by date (most recent first)
                var sortedItems = AllBookingItems.OrderByDescending(item => item.Date).ToList();
                AllBookingItems.Clear();
                foreach (var item in sortedItems)
                {
                    AllBookingItems.Add(item);
                }

                OnPropertyChanged(nameof(HasNoBookings));
                System.Diagnostics.Debug.WriteLine($"✅ Loaded {bookings.Count} bookings and {visits.Count} visits");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 Failed to load bookings/visits: {ex.Message}");
            }
        }

        public async Task RefreshDataAsync()
        {
            await LoadDataAsync();
        }

        // ==================== NAVIGATION ====================
        private void NavigateToHome()
        {
            CurrentContent = new HomeContentView { DataContext = this };
        }

        private void NavigateToEvents()
        {
            CurrentContent = new EventsContentView { DataContext = this };
        }

        private void NavigateToInfo()
        {
            CurrentContent = new InfoContentView { DataContext = this };
        }

        private void NavigateToMyBookings()
        {
            CurrentContent = new MyBookingsContentView { DataContext = this };
            _ = LoadMyBookingsAsync();
        }

        private void Logout()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            CurrentVisitor = null;

            CloseCurrentWindow();
        }

        // ==================== ACTIONS ====================
        private void RegisterForVisit()
        {
            MessageBox.Show("Registration functionality coming soon!", "Info",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async Task BookEventAsync(object? parameter)
        {
            if (CurrentVisitor == null)
            {
                MessageBox.Show("Please log in to book an event.", "Login Required",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Event? preSelectedEvent = parameter as Event;

            var bookingWindow = new OBHP_Management_System.Views.VisitorDash.BookingWindowView(CurrentVisitor, preSelectedEvent);

            bookingWindow.Owner = Application.Current.Windows
               .OfType<Window>()
               .FirstOrDefault(w => w.IsActive);

            var result = bookingWindow.ShowDialog();



            if (result == true)
            {
                // Refresh data after successful booking
                await RefreshDataAsync();
            }
        }

        private async Task BookVisitAsync()
        {
            if (CurrentVisitor == null)
            {
                MessageBox.Show("Please log in to book a visit.", "Login Required",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var visitBookingWindow = new Views.VisitorDash.VisitBookingWindowView(CurrentVisitor);

            visitBookingWindow.Owner = Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.IsActive);

            var result = visitBookingWindow.ShowDialog();

            if (result == true)
            {
                // Refresh data after successful booking
                await RefreshDataAsync();
            }
        }

        private async Task CancelBookingItemAsync(object? parameter)
        {
            if (parameter is not BookingItem bookingItem) return;

            var itemType = bookingItem.Type == BookingItemType.EventBooking ? "event booking" : "park visit";

            var result = MessageBox.Show(
                $"Are you sure you want to cancel this {itemType}?\n\n" +
                $"{bookingItem.Title}\n" +
                $"Date: {bookingItem.FormattedDate}\n" +
                $"Total: ${bookingItem.TotalPrice:F2}\n\n" +
                $"This action cannot be undone.",
                "Confirm Cancellation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    IsLoading = true;

                    if (bookingItem.Type == BookingItemType.EventBooking && bookingItem.OriginalBooking != null)
                    {
                        // Cancel event booking
                        var booking = bookingItem.OriginalBooking;

                        // Delete the booking
                        await _databaseService.Bookings.DeleteAsync(booking.Id);

                        // Update event booking count (decrease)
                        if (booking.Event != null)
                        {
                            booking.Event.CurrentBookings -= booking.NumberOfTickets;
                            await _databaseService.Events.UpdateBookingCountAsync(
                                booking.EventId,
                                booking.Event.CurrentBookings);
                        }

                        System.Diagnostics.Debug.WriteLine($"✅ Cancelled event booking {booking.Id}");
                    }
                    else if (bookingItem.Type == BookingItemType.ParkVisit && bookingItem.OriginalVisit != null)
                    {
                        // Cancel park visit
                        var visit = bookingItem.OriginalVisit;

                        await _databaseService.Visits.DeleteAsync(visit.Id);

                        System.Diagnostics.Debug.WriteLine($"✅ Cancelled park visit {visit.Id}");
                    }

                    MessageBox.Show(
                        $"Your {itemType} has been successfully cancelled.",
                        "Cancellation Successful",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    // Refresh the bookings list
                    await RefreshDataAsync();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"💥 Cancellation failed: {ex.Message}");
                    MessageBox.Show(
                        $"Failed to cancel {itemType}: {ex.Message}",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
                finally
                {
                    IsLoading = false;
                }
            }
        }

        private void ViewEventDetails(object? parameter)
        {
            if (parameter is not Event selectedEvent) return;

            var detailsWindow = new Views.VisitorDash.EventDetailsWindow(selectedEvent, CurrentVisitor)
            {
                Owner = Application.Current.Windows
                    .OfType<Window>()
                    .FirstOrDefault(w => w.IsActive)
            };

            detailsWindow.ShowDialog();
        }

        private void ViewAttractionDetails(object? parameter)
        {
            if (parameter is not Attraction selectedAttraction) return;

            var detailsWindow = new Views.VisitorDash.AttractionDetailsView(selectedAttraction)
            {
                Owner = Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.IsActive)
            };

            detailsWindow.ShowDialog();
        }
        private void CloseCurrentWindow()
        {
            Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.DataContext == this)
                ?.Close();
        }
    }
}