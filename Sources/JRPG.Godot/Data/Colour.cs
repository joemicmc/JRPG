using Godot;

namespace JRPG.Godot.Data;

public static class Colour
{
	public static readonly Color Black = Color.Color8(0, 0, 0);

	public static readonly Color Grey = Color.Color8(132, 130, 132);

	public static readonly Color LightGrey = Color.Color8(198, 195, 198);

	public static readonly Color White = Color.Color8(255, 251, 255);

	public static readonly Color Blue = Color.Color8(0, 0, 255);

	public static readonly Color Magenta = Color.Color8(198, 0, 198);

	public static readonly Color Cyan = Color.Color8(0, 251, 255);

	public static readonly Color Brown = Color.Color8(132, 97, 0);

	public static readonly Color Vermilion = Color.Color8(198, 65, 33);

	public static readonly Color Peach = Color.Color8(255, 195, 132);

	public static readonly Color Red = Color.Color8(255, 0, 0);

	public static readonly Color Orange = Color.Color8(255, 130, 0);

	public static readonly Color Yellow = Color.Color8(255, 251, 0);

	public static readonly Color Green = Color.Color8(0, 130, 66);

	public static readonly Color Lime = Color.Color8(0, 251, 0);

	public static Color FromName(ColourName colourName)
	{
		return colourName switch
		{
			ColourName.Black => Black,
			ColourName.Grey => Grey,
			ColourName.LightGrey => LightGrey,
			ColourName.White => White,
			ColourName.Blue => Blue,
			ColourName.Magenta => Magenta,
			ColourName.Cyan => Cyan,
			ColourName.Brown => Brown,
			ColourName.Vermilion => Vermilion,
			ColourName.Peach => Peach,
			ColourName.Red => Red,
			ColourName.Orange => Orange,
			ColourName.Yellow => Yellow,
			ColourName.Green => Green,
			ColourName.Lime => Lime,
			_ => Black,
		};
	}
}
