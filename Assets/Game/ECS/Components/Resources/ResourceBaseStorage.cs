namespace Game.ECS.Components
{
    public struct ResourceBaseStorage
    {
        public int Wood;
        public int Stone;
        public int Food;

        public int GetAmount(Game.Shared.Contracts.ResourceKind kind)
        {
            switch (kind)
            {
                case Game.Shared.Contracts.ResourceKind.Wood: return Wood;
                case Game.Shared.Contracts.ResourceKind.Stone: return Stone;
                case Game.Shared.Contracts.ResourceKind.Food: return Food;
                default: return 0;
            }
        }

        public void Add(Game.Shared.Contracts.ResourceKind kind, int amount)
        {
            if (amount <= 0)
                return;

            switch (kind)
            {
                case Game.Shared.Contracts.ResourceKind.Wood: Wood += amount; break;
                case Game.Shared.Contracts.ResourceKind.Stone: Stone += amount; break;
                case Game.Shared.Contracts.ResourceKind.Food: Food += amount; break;
            }
        }
    }
}
