using RimWorld;

namespace DannieDouble
{
    [DefOf]
    public static class DefsOf
    {
        public static StorytellerDef DD_DannieDouble;
        public static StorytellerDef Randy;
        public static IncidentCategoryDef DiseaseAnimal;
        static DefsOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(DefsOf));
        }
    }
}
