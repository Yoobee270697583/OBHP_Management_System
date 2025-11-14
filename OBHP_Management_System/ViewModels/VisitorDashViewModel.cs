using OBHP_Management_System.Commands;
using OBHP_Management_System.Models;
using OBHP_Management_System.Services;
using OBHP_Management_System.Views.VisitorDash.Content;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace OBHP_Management_System.ViewModels
{
    public class VisitorDashViewModel : INotifyPropertyChanged
    {
        // ==================== INOTIFYPROPERTYCHANGED IMPLEMENTATION ====================
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        // ==================== PRIVATE FIELDS (BACKING FIELDS FOR PROPERTIES) ====================
        private Visitor? _currentVisitor; // Holds the logged in visitor data
        private object? _currentContent; // Current content area (Home/Events/Info)

        // ==================== PUBLIC PROPERTIES (FOR DATA BINDING) ====================
        // Current logged in visitor
        public Visitor? CurrentVisitor
        {
            get => _currentVisitor;
            set
            {
                _currentVisitor = value;
                OnPropertyChanged();
            }
        }

        public object? CurrentContent
        {
            get => _currentContent;
            set
            {
                _currentContent = value;
                OnPropertyChanged();
            }
        }

        // ==================== OBSERVABLE COLLECTIONS (FOR LIST BINDING) ====================
        // List of events shown in the featured events section
        public ObservableCollection<Event> FeaturedEvents { get; set; } = new ObservableCollection<Event>();

        // List of All Events
        public ObservableCollection<Event> AllEvents { get; set; } = new ObservableCollection<Event>();

        // List of visitor's bookings (for "My Bookings" functionality)
        public ObservableCollection<Booking> MyBookings { get; set; } = new ObservableCollection<Booking>();

        // List of popular attractions (hardcoded)
        public ObservableCollection<string> PopularAttractions { get; set; } = new ObservableCollection<string>();

        // ==================== COMMANDS (FOR BUTTON BINDING) ====================
        // Quick action commands
        public ICommand RegisterForVisitCommand { get; set; }   // "Register Now" button
        public ICommand ViewEventsCommand { get; set; }         // "View Events" button
        public ICommand ViewParkInfoCommand { get; set; }       // "Learn More" button

        // Navigation Commands - bound to nav bar buttons
        public ICommand HomeCommand { get; set; }               // "Home" nav button
        public ICommand EventsCommand { get; set; }             // "Events" nav button
        public ICommand InfoCommand { get; set; }               // "Info" nav button

        // Event Booking Commands - Bound to event cards
        public ICommand BookEventCommand { get; set; }          // "Book Now" buttons on events
        public ICommand ViewMyBookingsCommand { get; set; }     // View Booking History

        // ==================== CONSTRUCTOR ====================
        public VisitorDashViewModel(Visitor? loggedInVisitor = null)
        {
            InitializeCollections();            // Create empty collections
            InitializeCommands();               // Set up all command bindings
            LoadSampleData(loggedInVisitor);    // Load Demo data for UI Testing
            NavigateToHome();                   // Start at home
        }

        // ==================== INITIALIZATION METHODS ====================

        // Creates all the ObservableCollection instances
        private void InitializeCollections()
        {
            // Initialize collections as empty - will be populated later
            AllEvents = new ObservableCollection<Event>();
            FeaturedEvents = new ObservableCollection<Event>();
            MyBookings = new ObservableCollection<Booking>();
            PopularAttractions = new ObservableCollection<Attraction>();
        }

        // Sets up all ICommand instances with RelayCommand
        private void InitializeCommands()
        {
            // Create RelayCommand instances for each button/action
            // Quick Action Commands
            RegisterForVisitCommand = new RelayCommand(
                executeMethod: (param) => RegisterForVisit(),
                CanExecuteMethod: (param) => CanRegisterForVisit(param)
            );
            ViewEventsCommand = new RelayCommand(
                executeMethod: (param) => ViewAllEvents(),
                CanExecuteMethod: (param) => true
            );
            ViewParkInfoCommand = new RelayCommand(
                executeMethod: (param) => ViewParkInfo(),
                CanExecuteMethod: (param) => true
            );

            // Navigation Commands
            HomeCommand = new RelayCommand(
                executeMethod: (param) => NavigateToHome(),
                CanExecuteMethod: (param) => true
            );
            EventsCommand = new RelayCommand(
                executeMethod: (param) => NavigateToEvents(),
                CanExecuteMethod: (param) => true
            );
            InfoCommand = new RelayCommand(
                executeMethod: (param) => NavigateToInfo(),
                CanExecuteMethod: (param) => true
            );

            // Bookings Commands
            BookEventCommand = new RelayCommand(
                executeMethod: (param) => BookEvent(param),
                CanExecuteMethod: (param) => CanBookEvent(param)
            );
            ViewMyBookingsCommand = new RelayCommand(
                executeMethod: (param) => ViewMyBookings(),
                CanExecuteMethod: (param) => CanViewMyBookings(param)
            );
        }

        // Loads demo/sample data for development and testing
        private void LoadSampleData(Visitor? loggedInVisitor = null)
        {
            // Add sample events, attractions, etc. for UI development
            // Pass visitor from the login window
            if (loggedInVisitor != null)
            {
                CurrentVisitor = loggedInVisitor;
            }
            else
            {
                // Fallback for development
                CurrentVisitor = SampleDataService.GetSampleVisitors().First();
            }

            // Sample featured events
            LoadFeaturedEvents();

            // Load all events for event page
            LoadAllEvents();

            // Popular attractions
            LoadPopularAttractions();

        }

        // ==================== NAVIGATION METHODS ====================
        private void NavigateToHome()
        {
            // Handle Home navigation
            // Clear current content to show dashboard
            CurrentContent = new HomeContentView() { DataContext = this };
        }
        private void NavigateToEvents()
        {
            // Handle Events navigation
            CurrentContent = new EventsContentView() { DataContext = this };
        }
        private void NavigateToInfo()
        {
            // Handle Info navigation
            CurrentContent = new InfoContentView() { DataContext = this };

        }

        // ==================== ACTION METHODS (COMMAND IMPLEMENTATIONS) ====================
        private void RegisterForVisit()
        {
            // Navigate to registration/booking form
            System.Windows.MessageBox.Show("Register for Visit clicked!");
        }
        private void ViewAllEvents()
        {
            // Navigate to full events list
            System.Windows.MessageBox.Show("View Events clicked!");
        }
        private void ViewParkInfo()
        {
            // Navigate to park information
            System.Windows.MessageBox.Show("Park Info clicked!");
        }

        // Event Booking Actions
        private void BookEvent(object parameter)
        {
            // Handle event booking (parameter will be Event object)
            if (parameter is Event evt)
            {
                System.Windows.MessageBox.Show($"Booking event: {evt.Title}");
            }
        }
        private void ViewMyBookings()
        {
            // Show currentVisitors event booking history
        }

        // ==================== DATA LOADING METHODS ====================
        private void LoadVisitorBookings()
        {
            // Load current visitors bookings
        }

        private void LoadAllEvents()
        {
            AllEvents.Clear();
            foreach (var evt in GetAllEvents())
            {
                AllEvents.Add(evt);
            }
        }
        private List<Event> GetAllEvents()
        {
            return new List<Event>
            {
                new Event
                {
                    Id = 1,
                    Title = "Kiwi House Night Tour",
                    Description = "See our nocturnal kiwis in action during this exclusive evening experience",
                    EventDate = DateTime.Now.AddDays(7).Date.AddHours(19),
                    Duration = TimeSpan.FromHours(2),
                    MaxCapacity = 20,
                    CurrentBookings = 12,
                    Price = 25.00m,
                    IsActive = true
                },
                new Event
                {
                    Id = 2,
                    Title = "Reptile Encounter",
                    Description = "Get up close with native reptiles and learn about conservation",
                    EventDate = DateTime.Now.AddDays(8).Date.AddHours(18),
                    Duration = TimeSpan.FromHours(1.5),
                    MaxCapacity = 15,
                    CurrentBookings = 8,
                    Price = 20.00m,
                    IsActive = true
                },
                // Additional Events for the Events page
                new Event
                {
                    Id = 3,
                    Title = "Heritage Museum Tour",
                    Description = "Discover the rich Māori and colonial history of the region",
                    EventDate = DateTime.Now.AddDays(5).Date.AddHours(10),
                    Duration = TimeSpan.FromHours(1),
                    MaxCapacity = 30,
                    CurrentBookings = 18,
                    Price = 15.00m,
                    IsActive = true
                },
                new Event
                {
                    Id = 4,
                    Title = "Bird Feeding Experience",
                    Description = "Help feed our native birds and learn about conservation efforts",
                    EventDate = DateTime.Now.AddDays(6).Date.AddHours(14),
                    Duration = TimeSpan.FromMinutes(45),
                    MaxCapacity = 25,
                    CurrentBookings = 5,
                    Price = 12.00m,
                    IsActive = true
                },
                new Event
                {
                    Id = 5,
                    Title = "Photography Workshop",
                    Description = "Learn wildlife photography techniques with our expert guides",
                    EventDate = DateTime.Now.AddDays(10).Date.AddHours(9),
                    Duration = TimeSpan.FromHours(3),
                    MaxCapacity = 12,
                    CurrentBookings = 8,
                    Price = 45.00m,
                    IsActive = true
                },
                new Event
                {
                    Id = 6,
                    Title = "Children's Nature Walk",
                    Description = "Family-friendly guided walk perfect for young explorers",
                    EventDate = DateTime.Now.AddDays(9).Date.AddHours(11),
                    Duration = TimeSpan.FromHours(1),
                    MaxCapacity = 20,
                    CurrentBookings = 15,
                    Price = 8.00m,
                    IsActive = true
                }
            };
        }
        // Popular Attractions Samples
        private void LoadPopularAttractions()
        {
            var attractions = new List<Attraction>
            {
                new Attraction
                {
                    Id = 1,
                    Name = "Museum",
                    Description = "Maori & colonial history"
                },
                new Attraction
                {
                    Id = 2,
                    Name = "Kiwi House",
                    Description = "Nocturnal bird sanctuary"
                },
                new Attraction
                {
                    Id = 3,
                    Name = "Bird Exhibits",
                    Description = "Native bird aviaries"
                },
                new Attraction
                {
                    Id = 4,
                    Name = "Reptile House",
                    Description = "Native reptile encounters"
                }
            };
            PopularAttractions.Clear();
            foreach (var attraction in attractions)
            {
                PopularAttractions.Add(attraction);
            }
        }
        private void LoadFeaturedEvents()
        {
            // Load events for the featured section
            var sampleEvents = new List<Event>
            {
                new Event
                {
                    Id = 1,
                    Title = "Kiwi House Night Tour",
                    Description = "See our nocturnal kiwis in action during this exclusive evening experience",
                    EventDate = DateTime.Now.AddDays(7).Date.AddHours(19), // 7PM next week
                    Duration = TimeSpan.FromHours(2),
                    MaxCapacity = 20,
                    CurrentBookings = 12,
                    Price = 25.00m,
                    IsActive = true,
                    Image = "pack://application:,,,/Images/FeaturedEvent/KiwiHouseNightTour.png"
                },
                new Event
                {
                    Id = 2,
                    Title = "Reptile Encounter",
                    Description = "Get up close with native reptiles and learn about conservation",
                    EventDate = DateTime.Now.AddDays(8).Date.AddHours(18), // 6PM day after
                    Duration = TimeSpan.FromHours(1.5),
                    MaxCapacity = 15,
                    CurrentBookings = 8,
                    Price = 20.00m,
                    IsActive = true,
                    Image = "pack://application:,,,/Images/FeaturedEvent/HeritageMuseum.png"

                },
                new Event
                {
                    Id = 3,
                    Title = "Heritage Museum Tour",
                    Description = "Discover the rich Māori and colonial history of the region",
                    EventDate = DateTime.Now.AddDays(5).Date.AddHours(10),
                    Duration = TimeSpan.FromHours(1),
                    MaxCapacity = 30,
                    CurrentBookings = 18,
                    Price = 15.00m,
                    IsActive = true,
                    Image = "pack://application:,,,/Images/FeaturedEvent/ReptileEncounter.png"
                },
            };

            FeaturedEvents.Clear();
            foreach (var eventItem in sampleEvents)
            {
                FeaturedEvents.Add(eventItem);
            }
        }

        // ==================== CANEXECUTE METHODS (COMMAND VALIDATION) ====================
        private bool CanRegisterForVisit(object parameter)
        {
            // Return true if visitor can register
            return true; // Until properly implemented
        }
        private bool CanBookEvent(object parameter)
        {
            // Check if event can be booked (not full, active, etc.)
            return true; // Until properly implemented
        }
        private bool CanViewMyBookings(object parameter)
        {
            // Check if visitor has bookings to view
            return true; // Until properly implemented

        }
    }
}
