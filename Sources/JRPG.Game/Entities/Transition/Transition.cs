using Godot;
using JRPG.Game.Data;

namespace JRPG.Game.Entities.Transition;

[Icon("res://Content/Icons/Transition.svg")]
public partial class Transition : CanvasLayer
{
	private const float PauseRadius = 0.2f;

	private static readonly Color[] Colours = [Colour.Black, Colour.Blue, Colour.Magenta, Colour.Peach, Colour.White];

	private ColorRect _colorRect;

	private ColorRect _circleRect;

	public override void _Ready()
	{
		_colorRect = GetNode<ColorRect>("%ColorRect");
		_circleRect = GetNode<ColorRect>("%CircleRect");
	}

	public Task FadeFromBlackAsync(double duration)
	{
		return FadeAsync(duration, Colours);
	}

	public Task FadeToBlackAsync(double duration)
	{
		return FadeAsync(duration, [.. Colours.Reverse()]);
	}

	public async Task RevealAsync(double duration)
	{
		var viewport = GetViewport();
		var finalTransform = viewport.GetFinalTransform();

		// Screen pixels per game pixel, so the blocks match the integer-scaled game pixels.
		_circleRect.SetInstanceShaderParameter("pixel_size", finalTransform.Scale.X);
		_circleRect.SetInstanceShaderParameter("radius", 0.0f);
		_circleRect.Show();

		void SetRadius(float radius) => _circleRect.SetInstanceShaderParameter("radius", radius);

		var tween = _circleRect.CreateTween();
		tween.TweenMethod(Callable.From<float>(SetRadius), 0.0f, PauseRadius, duration * 0.4)
			.SetTrans(Tween.TransitionType.Quad)
			.SetEase(Tween.EaseType.Out);
		tween.TweenInterval(duration * 0.2);
		tween.TweenMethod(Callable.From<float>(SetRadius), PauseRadius, 1.0f, duration * 0.4)
			.SetTrans(Tween.TransitionType.Quad)
			.SetEase(Tween.EaseType.InOut);

		await _circleRect.ToSignal(tween, Tween.SignalName.Finished);
		_circleRect.Hide();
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
