using Godot;
using JRPG.Game.Extensions;
using JRPG.Game.Messages;

namespace JRPG.Game.Singletons;

public partial class InputManager : Node
{
	private ulong _lastPublishedFrame = ulong.MaxValue;

	public override void _Input(InputEvent @event)
	{
		if (@event is not InputEventKey { Pressed: true, Echo: false })
		{
			return;
		}

		var frame = Engine.GetProcessFrames();

		if (frame == _lastPublishedFrame)
		{
			return;
		}

		_lastPublishedFrame = frame;
		this.Publish(new AnyActionJustPressed { });
	}
}
