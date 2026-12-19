using Godot;

namespace JRPG.Game.Messages;

internal readonly struct Subscription
{
	public Node Owner { get; init; }

	public Delegate Handler { get; init; }
}
