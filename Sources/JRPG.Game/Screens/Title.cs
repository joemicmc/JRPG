using Godot;
using JRPG.Game.Extensions;
using JRPG.Game.Views.Transition;
using JRPG.Game.Views.UI;

namespace JRPG.Game.Screens;

public partial class Title : Node
{
	private Transition _transition;

	private Sprite _pressStart;

	public override async void _Ready()
	{
		_transition = GetNode<Transition>("%Transition");
		_pressStart = GetNode<Sprite>("%PressStart");

		await _transition.FadeToColoursAsync(1.0);

		await this.WaitAsync(1.0);

		_pressStart.Flash(1.0);
	}
}
