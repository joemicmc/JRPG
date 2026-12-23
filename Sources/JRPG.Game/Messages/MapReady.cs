using Godot;

namespace JRPG.Game.Messages;

public readonly struct MapReady
{
	public Texture2D Mask { get; init; }

	public Vector2 MaskOrigin { get; init; }

	public Vector2 MaskSize { get; init; }
}
