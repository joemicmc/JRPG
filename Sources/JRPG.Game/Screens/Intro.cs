using Godot;
using JRPG.Game.Extensions;
using JRPG.Game.Messages;
using JRPG.Game.Views;

namespace JRPG.Game.Screens;

public partial class Intro : Node
{
	private ImageView _splashImage;

	private TextView _companyText;

	public override async void _Ready()
	{
		_splashImage = GetNode<ImageView>("%SplashImage");
		_companyText = GetNode<TextView>("%CompanyText");

		await this.WaitAsync(1);

		this.Publish(new PlaySound { Name = "Glitch" });

		await _splashImage.GlitchAsync(0.2);

		_splashImage.Hide();

		await _companyText.CentreAsync(2.0);

		this.Publish(new PlaySound { Name = "Success" });

		await this.WaitAsync(1);

		this.Publish(new ChangeScreen { Name = "Title" });
	}
}
