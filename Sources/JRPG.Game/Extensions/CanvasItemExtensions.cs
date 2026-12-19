using Godot;
using JRPG.Game.Data;

namespace JRPG.Game.Extensions;

public static class CanvasItemExtensions
{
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
		item.Show();

		var tween = item.CreateTween()
			.SetLoops();

		tween.TweenInterval(duration);
		tween.TweenCallback(Callable.From(item.Hide));
		tween.TweenInterval(duration);
		tween.TweenCallback(Callable.From(item.Show));

		return tween;
	}
}
