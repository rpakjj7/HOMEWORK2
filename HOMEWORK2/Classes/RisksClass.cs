using System.ComponentModel;

namespace Risks
{
    public class RisksClass
    {
        [DisplayName("Уровень риска")]
        public string? level { get; set; }
        [DisplayName("Описание")]
        public string? description { get; set; }
        public StatisticData? statistics { get; set; }
        public ConsequensesData? consequences { get; set; }
        [DisplayName("Вероятность")]
        public string probability => statistics!.probability!;
        [DisplayName("Смертность")]
        public string mortality_rate => statistics!.mortality_rate!;
        [DisplayName("Физические последствия")]
        public string physical => consequences!.physical!;
        [DisplayName("Ментальные последствия")]
        public string mental => consequences!.mental!;
    }

    public class StatisticData
    {
        public string? probability { get; set; }
        public string? mortality_rate { get; set; }
    }
    
    public class ConsequensesData
    {
        public string? physical {  get; set; }
        public string? mental { get; set; }
    }
}
