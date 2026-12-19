using Godot;
using JRPG.Game.Data;

namespace JRPG.Game.Entities.Background;

[Tool]
[Icon("res://Content/Icons/FillColour.svg")]
public partial class FillColour : Control
{
	private ColourName _colourName = ColourName.Black;

	[Export]
	public ColourName ColourName
	{
		get => _colourName;
		set
		{
			_colourName = value;

			if (IsNodeReady())
			{
				SetColour();
			}
		}
	}

	public override void _Ready()
	{
		SetColour();
	}

	private void SetColour()
	{
		GetNode<ColorRect>("%ColorRect").Color = Colour.FromName(_colourName);
	}
}
