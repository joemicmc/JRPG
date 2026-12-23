using Godot;
using JRPG.Game.Entities.Transition;
using JRPG.Game.Entities.UI;
using JRPG.Game.Extensions;
using JRPG.Game.Messages;

namespace JRPG.Game.Screens;

public partial class Title : Screen
{
	private Transition _transition;

	private Sprite _pressSomething;

	private Tween _pressSomethingFlash;

	public override async void _Ready()
	{
		_transition = GetNode<Transition>("%Transition");
		_pressSomething = GetNode<Sprite>("%PressSomething");

		await _transition.FadeFromBlackAsync(1.0);

		_pressSomething.Show();
		_pressSomethingFlash = _pressSomething.Flash(1.0);

		this.Subscribe<AnyActionJustPressed>(() => this.Publish(new ChangeScreen { Name = "Field" }));
	}

	public override async Task ExitAsync()
	{
		await base.ExitAsync();

		_pressSomethingFlash.Stop();
		_pressSomething.Hide();

		await _transition.FadeToBlackAsync(1.0);
	}
}
