using Drugs;
using Effects;
using Risks;

namespace RootData
{
    public class Root
    {
        public List<EffectClass>? Effects { get; set; }
        public List<RisksClass >? Risks { get; set; }
        public List<DrugsClass>? Drugs { get; set; }
    }
}
