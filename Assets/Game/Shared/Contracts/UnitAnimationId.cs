namespace Game.Shared.Contracts
{
    /// <summary>
    /// Shared animation identifiers. This contract is independent from ECS.
    /// The integer values are stable and are not Animator parameter values.
    /// </summary>
    public enum UnitAnimationId : int
    {
        Idle = 0,
        Run = 1,
        Attack = 2,
        Death = 3
    }
}
