using OBHP_Management_System.Commands;
using OBHP_Management_System.Models;
using OBHP_Management_System.Services;
using OBHP_Management_System.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace OBHP_Management_System.ViewModels.VisitorViewModels
{
    public class VisitBookingWindowViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;
        private readonly Visitor _currentVisitor;
        private readonly Window _window;
        private DateTime _visitDate;
        private string _selectedVisitType;
        private int _numberOfGuests;
        private decimal _totalPrice;

        public VisitBookingWindowViewModel(Window window, Visitor currentVisitor)
        {
            _window = window;
            _currentVisitor = currentVisitor;
            _databaseService = ServiceLocator.Instance.GetService<DatabaseService>();

            // Initialize with default values
            _visitDate = DateTime.Today.AddDays(1); // Default to tomorrow
            _numberOfGuests = 1;
            _selectedVisitType = "General";

            InitializeVisitTypes();
            InitializeCommands();

            UpdateTotalPrice();

            OnPropertyChanged(nameof(FormattedVisitDate));
        }

        // ==================== PROPERTIES ====================

        public ObservableCollection<string> VisitTypes { get; private set; } = null!;

        public DateTime VisitDate
        {
            get => _visitDate;
            set
            {
                if (SetProperty(ref _visitDate, value))
                {
                    OnPropertyChanged(nameof(FormattedVisitDate));
                }
            }
        }

        public string SelectedVisitType
        {
            get => _selectedVisitType;
            set => SetProperty(ref _selectedVisitType, value);
        }

        public int NumberOfGuests
        {
            get => _numberOfGuests;
            set
            {
                if (SetProperty(ref _numberOfGuests, value))
                {
                    UpdateTotalPrice();
                }
            }
        }

        public decimal TotalPrice
        {
            get => _totalPrice;
            private set => SetProperty(ref _totalPrice, value);
        }

        public string FormattedVisitDate => VisitDate.ToString("dddd, MMMM dd, yyyy");
        public decimal PricePerGuest => 15.00m;


        // ==================== COMMANDS ====================

        public ICommand IncreaseGuestsCommand { get; private set; } = null!;
        public ICommand DecreaseGuestsCommand { get; private set; } = null!;
        public ICommand ConfirmVisitCommand { get; private set; } = null!;
        public ICommand CancelCommand { get; private set; } = null!;

        private void InitializeCommands()
        {
            IncreaseGuestsCommand = new RelayCommand(
                executeMethod: param => IncreaseGuests(),
                CanExecuteMethod: param => NumberOfGuests < 50 // Max 50 guests
            );

            DecreaseGuestsCommand = new RelayCommand(
                executeMethod: param => DecreaseGuests(),
                CanExecuteMethod: param => NumberOfGuests > 1
            );

            ConfirmVisitCommand = new RelayCommand(
                executeMethod: async param => await ConfirmVisitAsync(),
                CanExecuteMethod: param => CanConfirmVisit()
            );

            CancelCommand = new RelayCommand(
                executeMethod: param => _window.DialogResult = false,
                CanExecuteMethod: param => true
            );
        }

        // ==================== METHODS ====================

        private void InitializeVisitTypes()
        {
            VisitTypes = new ObservableCollection<string>
            {
                "General",
                "Educational",
                "Group Tour"
            };
        }

        private void UpdateTotalPrice()
        {
            TotalPrice = PricePerGuest * NumberOfGuests;
        }

        private void IncreaseGuests()
        {
            if (NumberOfGuests < 50)
            {
                NumberOfGuests++;
            }
        }

        private void DecreaseGuests()
        {
            if (NumberOfGuests > 1)
            {
                NumberOfGuests--;
            }
        }

        private bool CanConfirmVisit()
        {
            return VisitDate >= DateTime.Today &&
                   NumberOfGuests > 0 &&
                   !string.IsNullOrWhiteSpace(SelectedVisitType);
        }

        private async Task ConfirmVisitAsync()
        {
            try
            {
                var visit = new Visit
                {
                    VisitorId = _currentVisitor.Id,
                    VisitDate = VisitDate,
                    VisitType = SelectedVisitType,
                    NumberOfGuests = NumberOfGuests,
                    PricePerGuest = PricePerGuest,
                    IsCompleted = false
                };

                await _databaseService.Visits.AddAsync(visit);

                MessageBox.Show(
                    $"Visit successfully booked!\n\n" +
                    $"Date: {FormattedVisitDate}\n" +
                    $"Type: {SelectedVisitType}\n" +
                    $"Guests: {NumberOfGuests}\n" +
                    $"Total: ${visit.TotalPrice:F2}",
                    "Visit Confirmed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                _window.DialogResult = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 Visit booking failed: {ex.Message}");
                MessageBox.Show($"Visit booking failed: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}