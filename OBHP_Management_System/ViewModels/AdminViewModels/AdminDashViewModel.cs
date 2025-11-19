using OBHP_Management_System.Commands;
using OBHP_Management_System.Models;
using OBHP_Management_System.Services;
using OBHP_Management_System.ViewModels.Base;
using OBHP_Management_System.Views.AdminDashViews;
using OBHP_Management_System.Views.AdminDashViews.Content;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace OBHP_Management_System.ViewModels
{
    public class AdminDashViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;
        private object? _currentView;
        private Admin? _currentAdmin;
        private ObservableCollection<Visitor> _visitors = new();
        private ObservableCollection<Event> _events = new();
        private ObservableCollection<Visit> _visits = new();
        private ObservableCollection<Booking> _bookings = new();
        private bool _isLoading = false;
        private string _selectedMenuItem = "Dashboard";
        private Visitor? _selectedVisitor;
        private Event? _selectedEvent;
        private Visit? _selectedVisit;
        private Booking? _selectedBooking;
        private string _searchTerm = string.Empty;

        // ==================== CONSTRUCTOR ==================== 
        public AdminDashViewModel(Admin? admin = null)
        {
            System.Diagnostics.Debug.WriteLine("🏗️ AdminDashViewModel constructor started");
            _databaseService = ServiceLocator.Instance.GetService<DatabaseService>();
            _currentAdmin = admin;

            System.Diagnostics.Debug.WriteLine($"   Admin: {(_currentAdmin != null ? $"{_currentAdmin.FirstName} {_currentAdmin.LastName}" : "NULL")}");

            InitializeCommands();
            System.Diagnostics.Debug.WriteLine("   Commands initialized");

            // Load Events and visitors
            _ = LoadDataAsync();

            NavigateToDashboard();

            System.Diagnostics.Debug.WriteLine("✅ AdminDashViewModel constructor finished");
        }
        // ==================== PROPERTIES ==================== 
        public Admin? CurrentAdmin
        {
            get => _currentAdmin;
            set
            {
                SetProperty(ref _currentAdmin, value);
                OnPropertyChanged(nameof(WelcomeMessage));
            }
        }

        public object? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public ObservableCollection<Visitor> Visitors
        {
            get => _visitors;
            set => SetProperty(ref _visitors, value);
        }

        public ObservableCollection<Event> Events
        {
            get => _events;
            set => SetProperty(ref _events, value);
        }

        public ObservableCollection<Visit> Visits
        {
            get => _visits;
            set => SetProperty(ref _visits, value);
        }

        public ObservableCollection<Booking> Bookings
        {
            get => _bookings;
            set => SetProperty(ref _bookings, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public string SelectedMenuItem
        {
            get => _selectedMenuItem;
            set => SetProperty(ref _selectedMenuItem, value);
        }

        public Visitor? SelectedVisitor
        {
            get => _selectedVisitor;
            set => SetProperty(ref _selectedVisitor, value);
        }

        public Event? SelectedEvent
        {
            get => _selectedEvent;
            set => SetProperty(ref _selectedEvent, value);
        }

        public Visit? SelectedVisit
        {
            get => _selectedVisit;
            set => SetProperty(ref _selectedVisit, value);
        }

        public Booking? SelectedBooking
        {
            get => _selectedBooking;
            set => SetProperty(ref _selectedBooking, value);
        }

        public string SearchTerm
        {
            get => _searchTerm;
            set
            {
                if (SetProperty(ref _searchTerm, value))
                {
                    // Auto-reload all data when search term is cleared
                    if (string.IsNullOrWhiteSpace(_searchTerm))
                    {
                        _ = LoadDataAsync();
                    }
                }
            }
        }

        // Computed Properties
        public string WelcomeMessage => CurrentAdmin != null
            ? $"Welcome, {CurrentAdmin.FirstName} {CurrentAdmin.LastName}"
            : "Welcome Admin";
        public int TotalVisitors => Visitors?.Count ?? 0;
        public int TotalEvents => Events?.Count ?? 0;
        public int ActiveEvents => Events?.Count(e => e.IsActive) ?? 0;
        public int TotalVisits => Visits?.Count ?? 0;
        public int TotalBookings => Bookings?.Count ?? 0;

        // ==================== COMMANDS ====================
        public ICommand NavigateToDashboardCommand { get; private set; } = null!;
        public ICommand NavigateToVisitorsCommand { get; private set; } = null!;
        public ICommand NavigateToEventsCommand { get; private set; } = null!;
        public ICommand NavigateToBookingsCommand { get; private set; } = null!;

        public ICommand NavigateToAnalyticsCommand { get; private set; } = null!;
        public ICommand NavigateToMarketingCommand { get; private set; } = null!;
        public ICommand NavigateToVisitsCommand { get; private set; } = null!;
        public ICommand LogoutCommand { get; private set; } = null!;
        public ICommand SearchCommand { get; private set; } = null!;

        // CRUD OPERATIONS
        public ICommand DeleteVisitorCommand { get; private set; } = null!;
        public ICommand AddEventCommand { get; private set; } = null!;
        public ICommand EditEventCommand { get; private set; } = null!;
        public ICommand DeleteEventCommand { get; private set; } = null!;
        public ICommand EditVisitCommand { get; private set; } = null!;
        public ICommand DeleteVisitCommand { get; private set; } = null!;
        public ICommand EditBookingCommand { get; private set; } = null!;

        // ==================== METHODS ====================
        private void InitializeCommands()
        {
            NavigateToDashboardCommand = new RelayCommand(
                executeMethod: param => NavigateToDashboard(),
                CanExecuteMethod: param => CanNavigate()
            );
            NavigateToVisitorsCommand = new RelayCommand(
                executeMethod: param => NavigateToVisitors(),
                CanExecuteMethod: param => CanNavigate()
            );
            NavigateToEventsCommand = new RelayCommand(
                executeMethod: param => NavigateToEvents(),
                CanExecuteMethod: param => CanNavigate()
            );
            NavigateToAnalyticsCommand = new RelayCommand(
                executeMethod: param => NavigateToAnalytics(),
                CanExecuteMethod: param => CanNavigate()
            );
            NavigateToMarketingCommand = new RelayCommand(
                executeMethod: param => NavigateToMarketing(),
                CanExecuteMethod: param => CanNavigate()
            );
            NavigateToVisitsCommand = new RelayCommand(
                executeMethod: param => NavigateToVisits(),
                CanExecuteMethod: param => CanNavigate()
            );
            NavigateToBookingsCommand = new RelayCommand(
                executeMethod: param => NavigateToBookings(),
                CanExecuteMethod: param => CanNavigate()
            );
            LogoutCommand = new RelayCommand(
                executeMethod: param => Logout(),
                CanExecuteMethod: param => CanNavigate()
            );
            SearchCommand = new RelayCommand(
                executeMethod: param => PerformSearch(),
                CanExecuteMethod: param => !string.IsNullOrWhiteSpace(SearchTerm)
            );
            // CRUD Commands - Visitors
            DeleteVisitorCommand = new RelayCommand(
                executeMethod: param => DeleteVisitor(),
                CanExecuteMethod: param => SelectedVisitor != null && !IsLoading
            );

            // CRUD Commands - Events
            AddEventCommand = new RelayCommand(
                executeMethod: param => AddEvent(),
                CanExecuteMethod: param => !IsLoading
            );
            EditEventCommand = new RelayCommand(
                executeMethod: param => EditEvent(),
                CanExecuteMethod: param => SelectedEvent != null && !IsLoading
            );
            DeleteEventCommand = new RelayCommand(
                executeMethod: param => DeleteEvent(),
                CanExecuteMethod: param => SelectedEvent != null && !IsLoading
            );

            // CRUD Commands - Visits
            EditVisitCommand = new RelayCommand(
                executeMethod: param => EditVisit(),
                CanExecuteMethod: param => SelectedVisit != null && !IsLoading
            );
            DeleteVisitCommand = new RelayCommand(
                executeMethod: param => DeleteVisit(),
                CanExecuteMethod: param => SelectedVisit != null && !IsLoading
            );

            // CRUD Commands - Bookings
            EditBookingCommand = new RelayCommand(
                executeMethod: param => EditBooking(),
                CanExecuteMethod: param => SelectedBooking != null && !IsLoading
            );

        }
        private async Task LoadDataAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("📥 LoadDataAsync started");
                IsLoading = true;

                System.Diagnostics.Debug.WriteLine("   Loading visitors...");
                var visitors = await _databaseService.Visitors.GetAllAsync();
                System.Diagnostics.Debug.WriteLine($"   Loaded {visitors.Count} visitors");

                System.Diagnostics.Debug.WriteLine("   Loading events...");
                var events = await _databaseService.Events.GetAllAsync();
                System.Diagnostics.Debug.WriteLine($"   Loaded {events.Count} events");

                System.Diagnostics.Debug.WriteLine("   Loading visits...");
                var visits = await _databaseService.Visits.GetAllAsync();
                System.Diagnostics.Debug.WriteLine($"   Loaded {visits.Count} visits");

                System.Diagnostics.Debug.WriteLine("   Loading bookings...");
                var bookings = await _databaseService.Bookings.GetAllAsync();
                System.Diagnostics.Debug.WriteLine($"   Loaded {visits.Count} visits");

                Visits = new ObservableCollection<Visit>(visits);
                Visitors = new ObservableCollection<Visitor>(visitors);
                Events = new ObservableCollection<Event>(events);
                Bookings = new ObservableCollection<Booking>(bookings);

                // Notify computed properties
                OnPropertyChanged(nameof(TotalVisitors));
                OnPropertyChanged(nameof(TotalEvents));
                OnPropertyChanged(nameof(ActiveEvents));

                System.Diagnostics.Debug.WriteLine("✅ LoadDataAsync complete");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 LoadDataAsync error: {ex.Message}");
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }
        public async Task RefreshDataAsync()
        {
            await LoadDataAsync();
        }

        // Search Methods
        private void PerformSearch()
        {
            if (string.IsNullOrWhiteSpace(SearchTerm))
                return;

            System.Diagnostics.Debug.WriteLine($"🔍 Searching for: {SearchTerm}");

            // Determine which view is currently active and search accordingly
            if (SelectedMenuItem == "Visitors")
            {
                SearchVisitors();
            }
            else if (SelectedMenuItem == "Events")
            {
                SearchEvents();
            }
            else if (SelectedMenuItem == "Visits")
            {
                SearchVisits();
            }
            else if (SelectedMenuItem == "Bookings")
            {
                SearchBookings();
            }
        }
        private async void SearchBookings()
        {
            try
            {
                IsLoading = true;
                var allBookings = await _databaseService.Bookings.GetAllAsync();

                var filteredBookings = allBookings.Where(b =>
                    b.VisitorFullName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    b.EventTitle.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    b.Status.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    b.BookingDate.ToString("dd/MM/yyyy").Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)
                ).ToList();

                Bookings = new ObservableCollection<Booking>(filteredBookings);
                OnPropertyChanged(nameof(TotalBookings));

                System.Diagnostics.Debug.WriteLine($"   Found {filteredBookings.Count} bookings");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 SearchBookings error: {ex.Message}");
                MessageBox.Show($"Error searching Bookings: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }
        private async void SearchVisitors()
        {
            try
            {
                IsLoading = true;
                var allVisitors = await _databaseService.Visitors.GetAllAsync();

                var filteredVisitors = allVisitors.Where(v =>
                    v.FullName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    v.Email.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    v.PhoneNum.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)
                ).ToList();

                Visitors = new ObservableCollection<Visitor>(filteredVisitors);
                OnPropertyChanged(nameof(TotalVisitors));

                System.Diagnostics.Debug.WriteLine($"   Found {filteredVisitors.Count} visitors");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 SearchVisitors error: {ex.Message}");
                MessageBox.Show($"Error searching visitors: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async void SearchEvents()
        {
            try
            {
                IsLoading = true;
                var allEvents = await _databaseService.Events.GetAllAsync();

                var filteredEvents = allEvents.Where(e =>
                    e.Title.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    e.Description.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)
                ).ToList();

                Events = new ObservableCollection<Event>(filteredEvents);
                OnPropertyChanged(nameof(TotalEvents));
                OnPropertyChanged(nameof(ActiveEvents));

                System.Diagnostics.Debug.WriteLine($"   Found {filteredEvents.Count} events");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 SearchEvents error: {ex.Message}");
                MessageBox.Show($"Error searching events: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async void SearchVisits()
        {
            try
            {
                IsLoading = true;
                var allVisits = await _databaseService.Visits.GetAllAsync();

                var filteredVisits = allVisits.Where(v =>
                    v.VisitorFullName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    v.VisitType.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    v.VisitDate.ToString("dd/MM/yyyy").Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)
                ).ToList();

                Visits = new ObservableCollection<Visit>(filteredVisits);
                OnPropertyChanged(nameof(TotalVisits));

                System.Diagnostics.Debug.WriteLine($"   Found {filteredVisits.Count} visits");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 SearchVisits error: {ex.Message}");
                MessageBox.Show($"Error searching visits: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Navigation methods
        private void NavigateToDashboard()
        {
            System.Diagnostics.Debug.WriteLine("📄 Setting Selected Menu item to Dashboard");
            SelectedMenuItem = "Dashboard";
            System.Diagnostics.Debug.WriteLine("📄 Creating AdminDashboardView...");
            CurrentView = new AdminDashboardView();
            System.Diagnostics.Debug.WriteLine("✅ AdminDashboard created");
        }

        private void NavigateToVisitors()
        {
            System.Diagnostics.Debug.WriteLine("📄 Setting Selected Menu item to Visitors");
            SelectedMenuItem = "Visitors";
            System.Diagnostics.Debug.WriteLine("📄 Creating AllVisitorsView...");
            CurrentView = new AllVisitorsView();
            System.Diagnostics.Debug.WriteLine("✅ AllVisitors created");
        }

        private void NavigateToEvents()
        {
            System.Diagnostics.Debug.WriteLine("📄 Setting Selected Menu item to Events");
            SelectedMenuItem = "Events";
            System.Diagnostics.Debug.WriteLine("📄 Creating AllEventsView...");
            CurrentView = new AllEventsView();
            System.Diagnostics.Debug.WriteLine("✅ AllEvents created");
        }

        private void NavigateToVisits()
        {
            System.Diagnostics.Debug.WriteLine("📄 Setting Selected Menu item to Visits");
            SelectedMenuItem = "Visits";
            System.Diagnostics.Debug.WriteLine("📄 Creating AllVisitsView...");
            CurrentView = new AllVisitsView();
            System.Diagnostics.Debug.WriteLine("✅ AllVisits created");
        }
        private void NavigateToBookings()
        {
            System.Diagnostics.Debug.WriteLine("📄 Setting Selected Menu item to Bookings");
            SelectedMenuItem = "Bookings";
            System.Diagnostics.Debug.WriteLine("📄 Creating AllBookingsView...");
            CurrentView = new AllBookingsView();
            System.Diagnostics.Debug.WriteLine("✅ AllBookings created");
        }

        private void NavigateToAnalytics()
        {
            // TODO: Create AnalyticsView
            MessageBox.Show("Analytics view coming soon!", "Info",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void NavigateToMarketing()
        {
            // TODO: Create MarketingView
            MessageBox.Show("Marketing view coming soon!", "Info",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // ==================== CRUD METHODS ====================

        // -------- VISITOR CRUD --------

        private async void DeleteVisitor()
        {
            if (SelectedVisitor == null) return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete visitor '{SelectedVisitor.FullName}'?\n\n" +
                $"This will also delete all their visits and bookings.",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    IsLoading = true;
                    await _databaseService.Visitors.DeleteAsync(SelectedVisitor.Id);
                    await LoadDataAsync();
                    MessageBox.Show("Visitor deleted successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting visitor: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    IsLoading = false;
                }
            }
        }

        // -------- EVENT CRUD --------
        private async void AddEvent()
        {
            var eventEditorWindow = new Views.AdminDashViews.EventEditorWindow();
            eventEditorWindow.Owner = Application.Current.Windows
                .OfType<AdminShell>()
                .FirstOrDefault();

            var result = eventEditorWindow.ShowDialog();

            if (result == true)
            {
                // Refresh events list
                await RefreshDataAsync();
            }
        }

        private async void EditEvent()
        {
            if (SelectedEvent == null) return;

            var eventEditorWindow = new Views.AdminDashViews.EventEditorWindow(SelectedEvent);
            eventEditorWindow.Owner = Application.Current.Windows
                .OfType<AdminShell>()
                .FirstOrDefault();

            var result = eventEditorWindow.ShowDialog();

            if (result == true)
            {
                // Refresh events list
                await RefreshDataAsync();
            }
        }

        private async void DeleteEvent()
        {
            if (SelectedEvent == null) return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete event '{SelectedEvent.Title}'?\n\n" +
                $"This will also delete all bookings for this event.",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    IsLoading = true;
                    await _databaseService.Events.DeleteAsync(SelectedEvent.Id);
                    await LoadDataAsync();
                    MessageBox.Show("Event deleted successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting event: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    IsLoading = false;
                }
            }
        }

        // -------- VISIT CRUD --------

        private void EditVisit()
        {
            if (SelectedVisit == null) return;

            MessageBox.Show($"Edit Visit for: {SelectedVisit.VisitorFullName}\nDialog coming soon!",
                "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void DeleteVisit()
        {
            if (SelectedVisit == null) return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete this visit by '{SelectedVisit.VisitorFullName}' on {SelectedVisit.VisitDate:dd/MM/yyyy}?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    IsLoading = true;
                    await _databaseService.Visits.DeleteAsync(SelectedVisit.Id);
                    await LoadDataAsync();
                    MessageBox.Show("Visit deleted successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting visit: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    IsLoading = false;
                }
            }
        }

        // -------- BOOKING CRUD --------


        private void EditBooking()
        {
            if (SelectedBooking == null) return;

            MessageBox.Show($"Edit Booking for: {SelectedBooking.VisitorFullName}\nDialog coming soon!",
                "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Logout()
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Close current window and open main window
                var mainWindow = new MainWindow();
                mainWindow.Show();

                // Set current admin to null
                CurrentAdmin = null;

                // Close the admin dashboard window
                Application.Current.Windows
                    .OfType<AdminShell>()
                    .FirstOrDefault()
                    ?.Close();
            }
        }

        private bool CanNavigate()
        {
            return !IsLoading; // Can navigate only when not loading
        }
    }
}