namespace PracticeWork_8
{
    public class Plant
    {
        public int PlantId { get; set; }
        public string Species { get; set; } // Вид
        public string GrowingConditions { get; set; } // Умови
        public string BloomingPeriod { get; set; } // Цвітіння
        public string WaterNeeds { get; set; } // Полив
        public string FertilizerNeeds { get; set; } // Добрива
    }
}