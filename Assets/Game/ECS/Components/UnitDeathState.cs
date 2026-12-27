namespace Game.ECS.Components
{
    /// <summary>
    /// Delays returning a dead unit's visual to the pool until its Death clip
    /// has had time to play. A failed pool return is retried without log spam.
    /// </summary>
    public struct UnitDeathState
    {
        public float RemainingAnimationTime;
        public float RetryTimer;
        public bool ReturnFailureLogged;
    }
}
