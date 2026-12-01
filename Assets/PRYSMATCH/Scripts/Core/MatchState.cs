namespace Prysmatch.Core
{
    public enum MatchPhase { PreMatch, FirstHalf, HalfTime, SecondHalf, FullTime, Paused }
    public enum MatchEventType
    {
        KickOff, Goal, HalfTime, SecondHalfKickOff, FullTime, Substitution,
        Foul, YellowCard, RedCard, Corner, ThrowIn, FreeKick, Penalty,
        Offside, GoalKick, RestartTaken
    }

    public enum RestartType { None, KickOff, FreeKick, Penalty, Corner, ThrowIn, GoalKick }
}