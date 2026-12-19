using Godot;
using JRPG.Game.Extensions;
using JRPG.Game.Messages;

namespace JRPG.Game.Singletons;

public partial class ScreenManager : Node
{
	public override void _Ready()
	{
		this.Subscribe<ChangeScreen>(OnChangeScreen);
	}

	private void OnChangeScreen(ChangeScreen changeScreen)
	{
		Callable.From(() => SwitchScreen(changeScreen.Name))
			.CallDeferred();
	}

	private void SwitchScreen(string screenName)
	{
		var path = $"res://Screens/{screenName}.tscn";
		var scene = GD.Load<PackedScene>(path);

		if (scene == null)
		{
			GD.PushError($"Failed to load screen '{path}'.");
			return;
		}

		var nextScreen = scene.Instantiate();
		var tree = GetTree();
		var previousScreen = tree.CurrentScene;

		tree.Root.AddChild(nextScreen);
		tree.CurrentScene = nextScreen;

		previousScreen?.QueueFree();
	}
}
