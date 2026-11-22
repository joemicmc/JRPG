using Godot;

namespace JRPG.Game;

internal readonly struct Subscription
{
	public Node Owner { get; init; }

	public Delegate Handler { get; init; }
}
