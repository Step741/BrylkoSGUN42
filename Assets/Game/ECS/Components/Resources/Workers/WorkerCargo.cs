namespace Game.ECS.Components
{
    public struct WorkerCargo
    {
        public int Wood;
        public int Stone;
        public int Food;

        public int TotalAmount => Wood + Stone + Food;

        public void Add(Game.Shared.Contracts.ResourceKind kind, int amount)
        {
            if (amount <= 0)
                return;

            switch (kind)
            {
                case Game.Shared.Contracts.ResourceKind.Wood:
                    Wood += amount;
                    break;
                case Game.Shared.Contracts.ResourceKind.Stone:
                    Stone += amount;
                    break;
                case Game.Shared.Contracts.ResourceKind.Food:
                    Food += amount;
                    break;
            }
        }

        public void Clear()
        {
            Wood = 0;
            Stone = 0;
            Food = 0;
        }
    }
}
