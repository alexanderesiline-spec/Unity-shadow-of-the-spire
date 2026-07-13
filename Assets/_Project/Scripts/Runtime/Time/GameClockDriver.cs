using UnityEngine;
using ShadowsOfTheSpire.Core.Time;

namespace ShadowsOfTheSpire.Runtime.Time
{
    /// The only place UnityEngine.Time.deltaTime is read for simulation purposes. Runs before
    /// everything else so any script reading GameClock.Instance.Now later in the same frame sees
    /// an already-advanced clock.
    [DefaultExecutionOrder(-1000)]
    public sealed class GameClockDriver : MonoBehaviour
    {
        private void Update()
        {
            GameClock.Instance?.Tick(UnityEngine.Time.deltaTime);
        }
    }
}
