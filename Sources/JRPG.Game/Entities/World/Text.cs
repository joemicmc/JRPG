using Godot;

namespace JRPG.Game.Entities.World;

[Tool]
[Icon("res://Content/Icons/Text.svg")]
public partial class Text : Node2D
{
	private string _content = string.Empty;

	[Export]
	public string Content
	{
		get => _content;
		set
		{
			_content = value;

			if (IsNodeReady())
			{
				SetContent();
			}
		}
	}

	public override void _Ready()
	{
		SetContent();
	}

	private void SetContent()
	{
		GetNode<Label>("%Label").Text = _content;
	}
}
