using System.Collections.ObjectModel;
using System.Linq;

namespace PracticeWork_8
{
    public class MainViewModel : BindableBase
    {
        private readonly AppDbContext _dbContext;

        public MainViewModel()
        {
            _dbContext = new AppDbContext();
            _dbContext.Database.EnsureCreated();
            ReloadPlants();
        }

        public ObservableCollection<Plant> Plants { get; set; } = new ObservableCollection<Plant>();

        private string _totalCountInfo;
        public string TotalCountInfo
        {
            get => _totalCountInfo;
            set => SetProperty(ref _totalCountInfo, value);
        }

        private string _newSpecies;
        public string NewSpecies { get => _newSpecies; set => SetProperty(ref _newSpecies, value); }

        private string _newConditions;
        public string NewConditions { get => _newConditions; set => SetProperty(ref _newConditions, value); }

        private string _newWater;
        public string NewWater { get => _newWater; set => SetProperty(ref _newWater, value); }

        public void ReloadPlants()
        {
            var items = _dbContext.Plants.ToList();
            Plants.Clear();
            foreach (var item in items)
            {
                Plants.Add(item);
            }
            TotalCountInfo = $"Загальна кількість: {Plants.Count}";
        }

        public void SaveNewPlant()
        {
            if (string.IsNullOrEmpty(NewSpecies)) return;

            var plant = new Plant
            {
                Species = NewSpecies,
                GrowingConditions = NewConditions,
                WaterNeeds = NewWater
            };

            _dbContext.Plants.Add(plant);
            _dbContext.SaveChanges();

            ReloadPlants();
            ClearNewPlant();
        }

        public void ClearNewPlant()
        {
            NewSpecies = "";
            NewConditions = "";
            NewWater = "";
        }

        public void SortBySpecies()
        {
            var sorted = Plants.OrderBy(p => p.Species).ToList();
            Plants.Clear();
            foreach (var item in sorted)
            {
                Plants.Add(item);
            }
        }
    }
}