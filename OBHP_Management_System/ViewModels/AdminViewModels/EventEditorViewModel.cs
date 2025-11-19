using OBHP_Management_System.Commands;
using OBHP_Management_System.Models;
using OBHP_Management_System.Services;
using OBHP_Management_System.ViewModels.Base;
using System.Windows;
using System.Windows.Input;

namespace OBHP_Management_System.ViewModels.AdminViewModels
{
    public class EventEditorViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;
        private readonly Window _window;
        private readonly Event? _originalEvent;
        private readonly bool _isEditMode;

        private string _eventTitle = string.Empty;
        private string _description = string.Empty;
        private DateTime _eventDate = DateTime.Today.AddDays(7);
        private int _eventHour = 10;
        private int _eventMinute = 0;
        private double _durationHours = 1;
        private int _maxCapacity = 50;
        private decimal _price = 0;
        private bool _isActive = true;
        private bool _hasValidationErrors = false;
        private string _validationMessage = string.Empty;

        public EventEditorViewModel(Window window, Event? eventToEdit = null)
        {
            _window = window;
            _databaseService = ServiceLocator.Instance.GetService<DatabaseService>();
            _originalEvent = eventToEdit;
            _isEditMode = eventToEdit != null;

            InitializeCommands();

            if (_isEditMode && _originalEvent != null)
            {
                LoadEventData(_originalEvent);
            }
        }

        // ==================== PROPERTIES ====================

        public string WindowTitle => _isEditMode ? "Edit Event" : "Add New Event";
        public string SaveButtonText => _isEditMode ? "Update Event" : "Create Event";

        public string EventTitle
        {
            get => _eventTitle;
            set => SetProperty(ref _eventTitle, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public DateTime EventDate
        {
            get => _eventDate;
            set => SetProperty(ref _eventDate, value);
        }

        public int EventHour
        {
            get => _eventHour;
            set => SetProperty(ref _eventHour, value);
        }

        public int EventMinute
        {
            get => _eventMinute;
            set => SetProperty(ref _eventMinute, value);
        }

        public double DurationHours
        {
            get => _durationHours;
            set => SetProperty(ref _durationHours, value);
        }

        public int MaxCapacity
        {
            get => _maxCapacity;
            set => SetProperty(ref _maxCapacity, value);
        }

        public decimal Price
        {
            get => _price;
            set => SetProperty(ref _price, value);
        }

        public bool IsActive
        {
            get => _isActive;
            set => SetProperty(ref _isActive, value);
        }

        public bool HasValidationErrors
        {
            get => _hasValidationErrors;
            set => SetProperty(ref _hasValidationErrors, value);
        }

        public string ValidationMessage
        {
            get => _validationMessage;
            set => SetProperty(ref _validationMessage, value);
        }

        // ==================== COMMANDS ====================

        public ICommand SaveCommand { get; private set; } = null!;
        public ICommand CancelCommand { get; private set; } = null!;

        private void InitializeCommands()
        {
            SaveCommand = new RelayCommand(
                executeMethod: async param => await SaveEventAsync(),
                CanExecuteMethod: param => CanSave()
            );

            CancelCommand = new RelayCommand(
                executeMethod: param => _window.DialogResult = false,
                CanExecuteMethod: param => true
            );
        }

        // ==================== METHODS ====================

        private void LoadEventData(Event eventData)
        {
            EventTitle = eventData.Title;
            Description = eventData.Description;
            EventDate = eventData.EventDate.Date;
            EventHour = eventData.EventDate.Hour;
            EventMinute = eventData.EventDate.Minute;
            DurationHours = eventData.Duration.TotalHours;
            MaxCapacity = eventData.MaxCapacity;
            Price = eventData.Price;
            IsActive = eventData.IsActive;
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(EventTitle) &&
                   !string.IsNullOrWhiteSpace(Description) &&
                   MaxCapacity > 0 &&
                   Price >= 0;
        }

        private bool ValidateForm()
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(EventTitle))
                errors.Add("• Event title is required");

            if (string.IsNullOrWhiteSpace(Description))
                errors.Add("• Description is required");

            if (EventDate < DateTime.Today)
                errors.Add("• Event date cannot be in the past");

            if (MaxCapacity <= 0)
                errors.Add("• Max capacity must be greater than 0");

            if (Price < 0)
                errors.Add("• Price cannot be negative");

            if (_isEditMode && _originalEvent != null)
            {
                if (MaxCapacity < _originalEvent.CurrentBookings)
                    errors.Add($"• Max capacity cannot be less than current bookings ({_originalEvent.CurrentBookings})");
            }

            if (errors.Any())
            {
                ValidationMessage = string.Join("\n", errors);
                HasValidationErrors = true;
                return false;
            }

            HasValidationErrors = false;
            ValidationMessage = string.Empty;
            return true;
        }

        private async Task SaveEventAsync()
        {
            if (!ValidateForm())
                return;

            try
            {
                var eventDateTime = new DateTime(
                    EventDate.Year,
                    EventDate.Month,
                    EventDate.Day,
                    EventHour,
                    EventMinute,
                    0
                );

                if (_isEditMode && _originalEvent != null)
                {
                    // Update existing event
                    _originalEvent.Title = EventTitle;
                    _originalEvent.Description = Description;
                    _originalEvent.EventDate = eventDateTime;
                    _originalEvent.Duration = TimeSpan.FromHours(DurationHours);
                    _originalEvent.MaxCapacity = MaxCapacity;
                    _originalEvent.Price = Price;
                    _originalEvent.IsActive = IsActive;
                    // Image remains unchanged

                    await _databaseService.Events.UpdateAsync(_originalEvent);

                    MessageBox.Show(
                        $"Event '{EventTitle}' has been updated successfully!",
                        "Event Updated",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    // Create new event (without image)
                    var newEvent = new Event
                    {
                        Title = EventTitle,
                        Description = Description,
                        EventDate = eventDateTime,
                        Duration = TimeSpan.FromHours(DurationHours),
                        MaxCapacity = MaxCapacity,
                        CurrentBookings = 0,
                        Price = Price,
                        Image = string.Empty, // No image for new events
                        IsActive = IsActive
                    };

                    await _databaseService.Events.AddAsync(newEvent);

                    MessageBox.Show(
                        $"Event '{EventTitle}' has been created successfully!",
                        "Event Created",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }

                _window.DialogResult = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 Error saving event: {ex.Message}");
                MessageBox.Show(
                    $"Failed to save event: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}