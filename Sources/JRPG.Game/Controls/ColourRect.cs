using Godot;
using JRPG.Game.Data;

namespace JRPG.Game.Controls;

[Tool]
[GlobalClass]
public partial class ColourRect : ColorRect
{
	private ColourName _colourName = ColourName.Black;

	[Export]
	public ColourName ColourName
	{
		get => _colourName;
		set
		{
			_colourName = value;

			Color = Colour.FromName(value);
		}
	}
}
