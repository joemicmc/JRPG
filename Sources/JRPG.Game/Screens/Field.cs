using JRPG.Game.Entities.Transition;

namespace JRPG.Game.Screens;

public partial class Field : Screen
{
	private Transition _transition;

	public override async void _Ready()
	{
		_transition = GetNode<Transition>("Transition");

		await _transition.RevealAsync(1.0);
	}
}
