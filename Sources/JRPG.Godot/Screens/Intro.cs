using Godot;
using JRPG.Godot.Data;

namespace JRPG.Godot.Screens;

public partial class Intro : Node
{
	private TextureRect _splash;

	public override async void _Ready()
	{
		_splash = GetNode<TextureRect>("%Splash");

		await ToSignal(GetTree().CreateTimer(1), SceneTreeTimer.SignalName.Timeout);

		AudioManager.Instance.PlayGlitch();

		await Glitch();

		_splash.Hide();
	}

	private async Task Glitch()
	{
		var origin = _splash.Position;
		var palette = new[] { Colour.Red, Colour.Cyan, Colour.Lime, Colour.Magenta, Colour.Yellow, Colour.White };
		Random random = new();

		for (var i = 0; i < 4; i++)
		{
			_splash.Position = origin + new Vector2(random.Next(-12, 13), random.Next(-4, 5));
			_splash.Modulate = palette[random.Next(palette.Length)];
			await ToSignal(GetTree().CreateTimer(0.05), SceneTreeTimer.SignalName.Timeout);
		}

		_splash.Position = origin;
		_splash.Modulate = Colors.White;
	}
}
