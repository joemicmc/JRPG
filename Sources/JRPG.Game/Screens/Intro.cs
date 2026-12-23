using JRPG.Game.Entities.UI;
using JRPG.Game.Entities.World;
using JRPG.Game.Extensions;
using JRPG.Game.Messages;

namespace JRPG.Game.Screens;

public partial class Intro : Screen
{
	private Sprite _splash;

	private Text _company;

	public override async void _Ready()
	{
		_splash = GetNode<Sprite>("%Splash");
		_company = GetNode<Text>("%Company");

		await this.WaitAsync(1);

		this.Publish(new PlaySound { Name = "Glitch" });

		await _splash.GlitchAsync(0.2);

		_splash.Hide();

		await _company.MoveToCentreAsync(2.0);

		this.Publish(new PlaySound { Name = "Success" });

		await this.WaitAsync(1);

		this.Publish(new ChangeScreen { Name = "Title" });
	}
}
