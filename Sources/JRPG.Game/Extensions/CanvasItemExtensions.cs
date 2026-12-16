using Godot;
using JRPG.Game.Data;

namespace JRPG.Game.Extensions;

public static class CanvasItemExtensions
{
	public static async Task FadeToColoursAsync(this CanvasItem item, double duration)
	{
		var colours = new[] { Colour.Black, Colour.Blue, Colour.Magenta, Colour.Peach, Colour.White };
		item.Modulate = colours[0];
		var tween = item.CreateTween();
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
			tween.TweenCallback(Callable.From(() => item.Modulate = midpoint));
			tween.TweenInterval(interval);
			tween.TweenCallback(Callable.From(() => item.Modulate = colour));
		}

		await item.ToSignal(tween, Tween.SignalName.Finished);
	}

	public static async Task GlitchAsync(this CanvasItem item, double duration)
	{
		var origin = item.Get("position").AsVector2();
		var palette = new[] { Colour.Red, Colour.Cyan, Colour.Lime, Colour.Magenta, Colour.Yellow, Colour.White };
		Random random = new();

		for (var i = 0; i < 4; i++)
		{
			item.Set("position", origin + new Vector2(random.Next(-12, 13), random.Next(-4, 5)));
			item.Modulate = palette[random.Next(palette.Length)];
			await item.ToSignal(item.GetTree().CreateTimer(duration / 4), SceneTreeTimer.SignalName.Timeout);
		}

		item.Set("position", origin);
		item.Modulate = Colors.White;
	}

	public static async Task CentreAsync(this CanvasItem item, double duration)
	{
		var targetY = item.GetViewport().GetVisibleRect().Size.Y / 2;

		var tween = item.CreateTween()
			.SetTrans(Tween.TransitionType.Linear);

		tween.TweenProperty(item, "position:y", targetY, duration);

		await item.ToSignal(tween, Tween.SignalName.Finished);
	}

	public static Tween Flash(this CanvasItem item, double duration)
	{
		var tween = item.CreateTween()
			.SetLoops();

		tween.TweenCallback(Callable.From(item.Show));
		tween.TweenInterval(duration);
		tween.TweenCallback(Callable.From(item.Hide));
		tween.TweenInterval(duration);

		return tween;
	}
}
