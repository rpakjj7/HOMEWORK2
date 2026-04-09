using System.ComponentModel;

namespace Drugs
{
    public class DrugsClass
    {
        [DisplayName("Название")]
        public string? name { get; set; }
        [DisplayName("Тип")]
        public string? type { get; set; }
        [DisplayName("Происхождение")]
        public string?  origin { get; set; }
        [DisplayName("Статус")]
        public string? status { get; set; }
        
        public EffectsData? effects { get; set; }
        public RisksData? risks { get; set; }

        [System.ComponentModel.DisplayName("Краткосрочный эффект")]
        public string EffectShort => effects?.short_term;

        [System.ComponentModel.DisplayName("Долгосрочный эффект")]
        public string EffectLong => effects?.long_term;

        [System.ComponentModel.DisplayName("Уровень риска")]
        public string RiskLevel => risks?.level;

        [System.ComponentModel.DisplayName("Передозировка")]
        public string Overdose => risks?.overdose == true ? "Да" : "Нет";
    }

    public class EffectsData
    {
        public string? short_term { get; set; }
        public string? long_term { get; set; }
    }

    public class RisksData
    {
        public string? level { get; set; }
        public bool overdose { get; set; }
    }
}