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
        private string _searchText = string.Empty;  // ✅ Add this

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
        public bool HasNoBookings => MyBookings?.Count == 0;

        // ==================== OBSERVABLE COLLECTIONS ====================
        public ObservableCollection<Event> FeaturedEvents { get; set; } = new();
        public ObservableCollection<Event> AllEvents { get; set; } = new();
        public ObservableCollection<Event> FilteredEvents { get; set; } = new();
        public ObservableCollection<Booking> MyBookings { get; set; } = new();
        public ObservableCollection<Attraction> PopularAttractions { get; set; } = new();

        // ==================== COMMANDS ====================
        public ICommand RegisterForVisitCommand { get; private set; } = null!;
        public ICommand ViewEventsCommand { get; private set; } = null!;
        public ICommand ViewParkInfoCommand { get; private set; } = null!;
        public ICommand HomeCommand { get; private set; } = null!;
        public ICommand EventsCommand { get; private set; } = null!;
        public ICommand InfoCommand { get; private set; } = null!;
        public ICommand MyBookingsCommand { get; private set; } = null!;
        public ICommand BookEventCommand { get; private set; } = null!;
        public ICommand ViewMyBookingsCommand { get; private set; } = null!;
        public ICommand FilterEventsCommand { get; private set; } = null!;
        public ICommand LogoutCommand { get; private set; } = null!;


        // ==================== INITIALIZATION ====================
        private void InitializeCollections()
        {
            AllEvents = new ObservableCollection<Event>();
            FeaturedEvents = new ObservableCollection<Event>();
            FilteredEvents = new ObservableCollection<Event>();
            MyBookings = new ObservableCollection<Booking>();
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
                CanExecuteMethod: param => CanBookEvent(param)
            );

            ViewMyBookingsCommand = new RelayCommand(
                executeMethod: param => NavigateToMyBookings(),
                CanExecuteMethod: param => CurrentVisitor != null
            );

            // ✅ Add FilterEventsCommand
            FilterEventsCommand = new RelayCommand(
                executeMethod: param => FilterEvents(),
                CanExecuteMethod: param => true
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
                System.Diagnostics.Debug.WriteLine($"📥 Loading bookings for visitor {CurrentVisitor.Id}...");

                var bookings = await _databaseService.Bookings.GetBookingsByVisitorIdAsync(CurrentVisitor.Id);

                MyBookings.Clear();
                foreach (var booking in bookings)
                {
                    MyBookings.Add(booking);
                }

                OnPropertyChanged(nameof(HasNoBookings));
                System.Diagnostics.Debug.WriteLine($"✅ Loaded {MyBookings.Count} bookings");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 Failed to load bookings: {ex.Message}");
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
            if (parameter is not Event evt) return;

            if (CurrentVisitor == null)
            {
                MessageBox.Show("Please log in to book an event.", "Login Required",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (evt.IsFull)
            {
                MessageBox.Show($"Sorry, {evt.Title} is fully booked.", "Event Full",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Book '{evt.Title}' for ${evt.Price}?\n\n" +
                $"Date: {evt.FormattedDate}\n" +
                $"Available spots: {evt.AvailableSpots}",
                "Confirm Booking",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    IsLoading = true;

                    var booking = new Booking
                    {
                        VisitorId = CurrentVisitor.Id,
                        EventId = evt.Id,
                        BookingDate = DateTime.Now,
                        NumberOfTickets = 1,
                        TotalPrice = evt.Price,
                        Status = "Confirmed"
                    };

                    await _databaseService.Bookings.AddAsync(booking);
                    System.Diagnostics.Debug.WriteLine($"✅ Booking created for {evt.Title}");

                    evt.CurrentBookings++;
                    await _databaseService.Events.UpdateBookingCountAsync(evt.Id, evt.CurrentBookings);
                    System.Diagnostics.Debug.WriteLine($"✅ Event booking count updated to {evt.CurrentBookings}");

                    MessageBox.Show("Booking successful!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    await RefreshDataAsync();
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

        private void CloseCurrentWindow()
        {
            Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.DataContext == this)
                ?.Close();
        }

        // ==================== VALIDATION ====================
        private bool CanBookEvent(object? parameter)
        {
            if (parameter is Event evt)
            {
                return !IsLoading &&
                       CurrentVisitor != null &&
                       evt.IsActive &&
                       !evt.IsFull &&
                       evt.EventDate > DateTime.Now;
            }
            return false;
        }
    }
}