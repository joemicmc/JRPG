using Godot;

namespace JRPG.Game.Screens;

public partial class Screen : Node
{
	public virtual Task ExitAsync()
	{
		return Task.CompletedTask;
	}
}
