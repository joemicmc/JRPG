using Godot;
using JRPG.Game.Extensions;
using JRPG.Game.Messages;

namespace JRPG.Game.Singletons;

public partial class InputManager : Node
{
	public override void _Process(double delta)
	{
		foreach (var action in InputMap.GetActions())
		{
			if (Input.IsActionJustPressed(action))
			{
				this.Publish(new ActionJustPressed { Action = action });
			}
		}
	}
}
