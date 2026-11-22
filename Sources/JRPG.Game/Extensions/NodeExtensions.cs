using Godot;

namespace JRPG.Game.Extensions;

public static class NodeExtensions
{
	public static async Task WaitAsync(this Node node, double seconds)
	{
		await node.ToSignal(node.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
	}
}
