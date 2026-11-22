using Godot;

namespace JRPG.Game.Views;

[Tool]
[GlobalClass]
public partial class TextView : Node2D
{
	private string _text = string.Empty;

	[Export]
	public string Text
	{
		get => _text;
		set
		{
			_text = value;

			if (IsNodeReady())
			{
				SetText();
			}
		}
	}

	public override void _Ready()
	{
		SetText();
	}

	private void SetText()
	{
		GetNode<Label>("%Label").Text = _text;
	}
}
