using System;
using Dalamud.Game.ClientState.Conditions;
namespace Beastmaster;

/// <summary>
/// Whether the player has a Crucible run going. Anything that clicks a window or moves the character for the
/// player asks this first: having the plugin enabled, or a setting ticked, is not the same as using it.
/// </summary>
internal static class CrucibleRun {
	private const uint FirstTerritory=1339u;
	private const uint LastTerritory=1343u;
	private static readonly TimeSpan LeftAfter=TimeSpan.FromSeconds(3L);
	private static DateTime awaySinceUtc=DateTime.MinValue;
	public static bool Active { get; private set; }
	public static bool InCrucible {
		get {
			uint territory=DalamudApi.ClientState.TerritoryType;
			return territory>=FirstTerritory&&territory<=LastTerritory&&DalamudApi.Condition[ConditionFlag.BoundByDuty];
		}
	}
	public static void Begin(string because) {
		awaySinceUtc=DateTime.MinValue;
		if(!Active) {
			Active=true;
			DalamudApi.Log.Information("Crucible run started: {Because}",because);
		}
	}
	public static void End(string because) {
		awaySinceUtc=DateTime.MinValue;
		if(Active) {
			Active=false;
			DalamudApi.Log.Information("Crucible run ended: {Because}",because);
		}
	}
	/// <summary>Ends the run once entry is over and the player has been outside the Crucible for a moment.</summary>
	public static void Tick(bool entering) {
		if(!Active) {
			return;
		}
		if(entering||InCrucible||DalamudApi.Condition[ConditionFlag.BetweenAreas]||DalamudApi.Condition[ConditionFlag.BetweenAreas51]) {
			awaySinceUtc=DateTime.MinValue;
		}
		else if(awaySinceUtc==DateTime.MinValue) {
			awaySinceUtc=DateTime.UtcNow;
		}
		else if(DateTime.UtcNow-awaySinceUtc>=LeftAfter) {
			End("left the Crucible");
		}
	}
}
