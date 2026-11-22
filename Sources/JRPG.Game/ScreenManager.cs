using Godot;
using JRPG.Game.Extensions;
using JRPG.Game.Messages;

namespace JRPG.Game;

public partial class ScreenManager : Node
{
	private Node _currentScreen;

	public override void _Ready()
	{
		_currentScreen = LoadScreen("Intro");
		AddChild(_currentScreen);

		this.Subscribe<ChangeScreen>(OnChangeScreen);
	}

	private static Node LoadScreen(string screenName)
	{
		return GD.Load<PackedScene>($"res://Screens/{screenName}.tscn")
			.Instantiate<Node>();
	}

	private void OnChangeScreen(ChangeScreen changeScreen)
	{
		RemoveChild(_currentScreen);
		_currentScreen.QueueFree();

		_currentScreen = LoadScreen(changeScreen.Name);
		AddChild(_currentScreen);
	}
}
