using Godot;

namespace JRPG.Game.Entities.UI;

[Tool]
[Icon("res://Content/Icons/Sprite.svg")]
public partial class Sprite : Control
{
	private Texture2D _texture;

	[Export]
	public Texture2D Texture
	{
		get => _texture;
		set
		{
			_texture = value;

			if (IsNodeReady())
			{
				SetTexture();
			}
		}
	}

	public override void _Ready()
	{
		SetTexture();
	}

	private void SetTexture()
	{
		GetNode<TextureRect>("%TextureRect").Texture = _texture;
	}
}
