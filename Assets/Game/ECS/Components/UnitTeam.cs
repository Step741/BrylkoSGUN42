namespace Game.ECS.Components
{
    public enum UnitTeamId : byte
    {
        Player = 0,
        Enemy = 1
    }

    public struct UnitTeam
    {
        public UnitTeamId Value;
    }
}
