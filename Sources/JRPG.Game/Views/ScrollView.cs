using Godot;

namespace JRPG.Game.Views;

[Tool]
[GlobalClass]
public partial class ScrollView : Node2D
{
	private Texture2D _texture;

	private float _spriteY;

	private Vector2 _scrollSpeed;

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

	[Export]
	public float SpriteY
	{
		get => _spriteY;
		set
		{
			_spriteY = value;

			if (IsNodeReady())
			{
				SetSpriteY();
			}
		}
	}

	[Export]
	public Vector2 ScrollSpeed
	{
		get => _scrollSpeed;
		set
		{
			_scrollSpeed = value;

			if (IsNodeReady())
			{
				SetScrollSpeed();
			}
		}
	}

	public override void _Ready()
	{
		SetScrollSpeed();
		SetSpriteY();
		SetTexture();
	}

	private void SetScrollSpeed()
	{
		GetNode<Parallax2D>("%Parallax2D").Autoscroll = _scrollSpeed;
	}

	private void SetSpriteY()
	{
		var sprite = GetNode<Sprite2D>("%Sprite2D");
		sprite.Position = new Vector2(sprite.Position.X, _spriteY);
	}

	private void SetTexture()
	{
		GetNode<Sprite2D>("%Sprite2D").Texture = _texture;
	}
}
