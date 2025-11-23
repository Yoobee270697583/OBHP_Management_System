using OBHP_Management_System.Commands;
using OBHP_Management_System.Models;
using OBHP_Management_System.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace OBHP_Management_System.ViewModels.VisitorViewModels
{
    public class AttractionDetailsViewModel : ViewModelBase
    {
        private readonly Window _window;
        private readonly Attraction _attraction;

        public AttractionDetailsViewModel(Window window, Attraction attraction)
        {
            _window = window;
            _attraction = attraction;

            // Load static content based on attraction name
            LoadStaticContent();

            InitializeCommands();
        }

        // ==================== PROPERTIES ====================

        public string AttractionName => _attraction.Name;
        public string ShortDescription => _attraction.Description;

        private string _longDescription = string.Empty;
        public string LongDescription
        {
            get => _longDescription;
            set => SetProperty(ref _longDescription, value);
        }

        private string _openingHours = string.Empty;
        public string OpeningHours
        {
            get => _openingHours;
            set => SetProperty(ref _openingHours, value);
        }

        public ObservableCollection<string> Highlights { get; } = new();

        public bool HasHighlights => Highlights.Count > 0;

        // ==================== COMMANDS ====================

        public ICommand CloseCommand { get; private set; } = null!;

        private void InitializeCommands()
        {
            CloseCommand = new RelayCommand(
                executeMethod: param => _window.Close(),
                CanExecuteMethod: param => true
            );
        }

        // ==================== STATIC CONTENT ====================

        private void LoadStaticContent()
        {
            // Load static content based on the attraction name
            switch (_attraction.Name.ToLower())
            {
                case "museum":
                    LoadMuseumContent();
                    break;
                case "kiwi house":
                    LoadKiwiHouseContent();
                    break;
                case "bird exhibits":
                    LoadBirdExhibitsContent();
                    break;
                case "reptile house":
                    LoadReptileHouseContent();
                    break;
                default:
                    LoadDefaultContent();
                    break;
            }
        }

        private void LoadMuseumContent()
        {
            LongDescription = "Step into New Zealand's rich past at our Heritage Museum. Explore an extensive " +
                "collection of Māori taonga (treasures) and colonial artifacts that tell the story of our region's " +
                "fascinating history. Our interactive exhibits bring the past to life, featuring traditional Māori " +
                "carvings, weavings, and tools alongside colonial-era household items, farming equipment, and " +
                "historical photographs. The museum offers a unique opportunity to understand the cultural heritage " +
                "of Aotearoa and the early European settlement that shaped modern New Zealand.";

            OpeningHours = "Daily: 9:00 AM - 5:00 PM";

            Highlights.Add("Extensive collection of Māori taonga and artifacts");
            Highlights.Add("Colonial-era exhibits and historical photographs");
            Highlights.Add("Interactive displays and educational programs");
            Highlights.Add("Traditional Māori carvings and weavings");
            Highlights.Add("Guided tours available daily at 11 AM and 2 PM");
        }

        private void LoadKiwiHouseContent()
        {
            LongDescription = "Experience the magic of New Zealand's most iconic bird in our specially designed " +
                "Kiwi House. This nocturnal bird sanctuary recreates the kiwi's natural habitat, allowing you to " +
                "observe these rare and endangered birds in a carefully controlled environment. Our Kiwi House uses " +
                "reversed lighting to simulate nighttime during the day, giving you the rare opportunity to see kiwis " +
                "in their active state. Learn about ongoing conservation efforts to protect these unique flightless " +
                "birds and the challenges they face in the wild. The sanctuary is home to several kiwi species, " +
                "including the North Island brown kiwi and the little spotted kiwi.";

            OpeningHours = "Daily: 10:00 AM - 4:00 PM (Last entry 3:30 PM)";

            Highlights.Add("Multiple kiwi species in naturalistic enclosures");
            Highlights.Add("Reversed day-night lighting for optimal viewing");
            Highlights.Add("Educational displays on kiwi biology and conservation");
            Highlights.Add("Feeding demonstrations twice daily");
            Highlights.Add("Support vital kiwi conservation programs");
        }

        private void LoadBirdExhibitsContent()
        {
            LongDescription = "Immerse yourself in the diverse world of New Zealand's native birds at our expansive " +
                "Bird Exhibits. From the colorful kākā parrots to the melodious tūī, our aviaries showcase the " +
                "incredible variety of endemic and native bird species found throughout Aotearoa. Walk through our " +
                "free-flight aviaries where birds soar overhead in spacious enclosures designed to mimic their " +
                "natural habitats. Each exhibit features detailed information about the birds' behaviors, diets, " +
                "and conservation status. Don't miss the daily bird feeding sessions where our expert keepers share " +
                "fascinating insights about these remarkable creatures and the vital role they play in New Zealand's ecosystems.";

            OpeningHours = "Daily: 9:00 AM - 5:00 PM";

            Highlights.Add("Free-flight walk-through aviaries");
            Highlights.Add("Over 20 native bird species including kākā, tūī, and fantails");
            Highlights.Add("Daily keeper talks and feeding demonstrations");
            Highlights.Add("Photography-friendly viewing platforms");
            Highlights.Add("Learn about bird song and communication");
        }

        private void LoadReptileHouseContent()
        {
            LongDescription = "Discover the fascinating world of New Zealand's unique reptiles at our Reptile House. " +
                "Home to tuatara, geckos, and skinks, this exhibit showcases species found nowhere else on Earth. " +
                "The tuatara, a living fossil that has remained virtually unchanged for 200 million years, is the " +
                "star of our collection. Our climate-controlled environments replicate the natural habitats of these " +
                "remarkable creatures, from rocky coastlines to forest floors. Interactive displays explain the " +
                "evolutionary significance of New Zealand's reptiles and the conservation challenges they face from " +
                "habitat loss and introduced predators. Our knowledgeable staff are available to answer questions " +
                "and share their passion for these often-misunderstood animals.";

            OpeningHours = "Daily: 9:30 AM - 4:30 PM";

            Highlights.Add("Meet the ancient tuatara - a living fossil");
            Highlights.Add("Observe rare native gecko and skink species");
            Highlights.Add("Climate-controlled habitats mimicking natural environments");
            Highlights.Add("Educational talks on reptile conservation");
            Highlights.Add("Close-up viewing of these fascinating creatures");
        }

        private void LoadDefaultContent()
        {
            LongDescription = "Explore this wonderful attraction and discover the unique features that make it " +
                "a must-see destination at Orana Birdlife and Heritage Park. Our dedicated team is committed to " +
                "providing an educational and enjoyable experience for visitors of all ages.";

            OpeningHours = "Daily: 9:00 AM - 5:00 PM";

            Highlights.Add("Family-friendly environment");
            Highlights.Add("Educational exhibits and information");
            Highlights.Add("Expert staff available for questions");
        }
    }
}