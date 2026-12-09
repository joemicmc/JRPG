using Godot;
using JRPG.Godot.Data;

namespace JRPG.Godot.Controls;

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
