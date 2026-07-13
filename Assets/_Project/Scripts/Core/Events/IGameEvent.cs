namespace ShadowsOfTheSpire.Core.Events
{
    /// Marker interface constraining EventBus's generics to intentional game events rather than
    /// any arbitrary type. Every future world-change event (tile modified, NPC died, trade
    /// completed, trust changed, ...) is expected to implement this so the bus stays the single
    /// channel all world changes flow through, regardless of which actor caused them.
    public interface IGameEvent
    {
    }
}
