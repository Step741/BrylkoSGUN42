using Game.Shared.Contracts;

namespace Game.ECS.Components
{
    public struct ResourceSource
    {
        public ResourceKind Kind;
        public int RemainingAmount;

        public bool IsDepleted => RemainingAmount <= 0;
    }
}
