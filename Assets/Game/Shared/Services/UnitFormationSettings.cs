namespace Game.Shared.Services
{
    public sealed class UnitFormationSettings
    {
        public float Spacing { get; }
        public float SampleDistance { get; }

        public UnitFormationSettings(float spacing, float sampleDistance)
        {
            Spacing = spacing;
            SampleDistance = sampleDistance;
        }
    }
}
