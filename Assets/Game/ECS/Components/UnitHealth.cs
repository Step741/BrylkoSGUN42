namespace Game.ECS.Components
{
    public struct UnitHealth
    {
        public float Current;
        public float Max;

        public bool IsDead => Current <= 0f;
    }
}
