using System.ComponentModel;

namespace Effects
{
    public class EffectClass
    {
        [DisplayName("Название")]
        public string? name {  get; set; }
        [DisplayName("Описание")]
        public string? description { get; set; }
        public DetailsData? details { get; set; }
        public MedicalInfoData? medical_info { get; set; }

        [DisplayName("Длительность")]
        public string Duration => details?.duration;

        [DisplayName("Интенсивность")]
        public string Intensity => details?.intensity;

        [DisplayName("Начало действия")]
        public string Onset => details?.onset;

        [DisplayName("Механизм")]
        public string Mechanism => medical_info?.mechanism;

        [DisplayName("Излечимость")]
        public string Curability => medical_info?.curability;
    }

    public class DetailsData
    {
        public string? duration { get; set; }
        public string? intensity { get; set; }
        public string? onset { get; set; }
    }

    public class MedicalInfoData
    {
        public string? mechanism { get; set; }
        public string? curability { get; set; }
    }
}
