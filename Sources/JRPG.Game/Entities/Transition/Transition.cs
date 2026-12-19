using Godot;
using JRPG.Game.Data;

namespace JRPG.Game.Entities.Transition;

[Icon("res://Content/Icons/Transition.svg")]
public partial class Transition : CanvasLayer
{
	private static readonly Color[] Colours = [Colour.Black, Colour.Blue, Colour.Magenta, Colour.Peach, Colour.White];

	private ColorRect _colorRect;

	public override void _Ready()
	{
		_colorRect = GetNode<ColorRect>("%ColorRect");
	}

	public Task FadeFromBlackAsync(double duration)
	{
		return FadeAsync(duration, Colours);
	}

	public Task FadeToBlackAsync(double duration)
	{
		return FadeAsync(duration, [.. Colours.Reverse()]);
	}

	private async Task FadeAsync(double duration, Color[] colours)
	{
		_colorRect.Modulate = colours[0];
		var tween = _colorRect.CreateTween();
		var interval = duration / ((colours.Length - 1) * 2);

		for (var i = 1; i < colours.Length; i++)
		{
			var previous = colours[i - 1];
			var colour = colours[i];
			var midpoint = new Color(
				(previous.R + colour.R) / 2,
				(previous.G + colour.G) / 2,
				(previous.B + colour.B) / 2,
				(previous.A + colour.A) / 2);
			tween.TweenInterval(interval);
			tween.TweenCallback(Callable.From(() => _colorRect.Modulate = midpoint));
			tween.TweenInterval(interval);
			tween.TweenCallback(Callable.From(() => _colorRect.Modulate = colour));
		}

		await _colorRect.ToSignal(tween, Tween.SignalName.Finished);
	}
}
