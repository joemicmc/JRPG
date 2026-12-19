using Godot;
using JRPG.Game.Entities.Transition;
using JRPG.Game.Entities.UI;
using JRPG.Game.Extensions;
using JRPG.Game.Messages;

namespace JRPG.Game.Screens;

public partial class Title : Node
{
	private Transition _transition;

	private Sprite _pressSomething;

	public override async void _Ready()
	{
		_transition = GetNode<Transition>("%Transition");
		_pressSomething = GetNode<Sprite>("%PressSomething");

		await _transition.FadeToColoursAsync(1.0);

		_pressSomething.Flash(1.0);

		this.Subscribe<ActionJustPressed>(() => this.Publish(new ChangeScreen { Name = "Field" }));
	}
}
