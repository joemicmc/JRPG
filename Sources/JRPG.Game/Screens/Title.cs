using Godot;
using JRPG.Game.Extensions;
using JRPG.Game.Views;

namespace JRPG.Game.Screens;

public partial class Title : Node
{
	private Control _view;

	private ImageView _pressStart;

	public override async void _Ready()
	{
		_view = GetNode<Control>("%View");
		_pressStart = GetNode<ImageView>("%PressStartImage");

		await _view.FadeToColoursAsync(1.0);

		await this.WaitAsync(1.0);

		_pressStart.Flash(1.0);
	}
}
