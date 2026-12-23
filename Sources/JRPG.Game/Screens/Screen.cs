using Godot;
using JRPG.Game.Extensions;

namespace JRPG.Game.Screens;

public partial class Screen : Node
{
	public virtual Task ExitAsync()
	{
		this.UnsubscribeAll();

		return Task.CompletedTask;
	}
}
