using Godot;

namespace JRPG.Game.Entities.World;

public partial class Actor : CharacterBody2D
{
	private TileMapLayer map;

	[Export]
	public float Speed { get; set; } = 100f;

	public override void _Ready()
	{
		map = GetNode<TileMapLayer>("../TileMapLayer");
	}

	public override void _PhysicsProcess(double delta)
	{
		var direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		var step = direction * Speed * (float)delta;

		// Each axis is checked separately so the actor can slide along blocked edges.
		var horizontal = GlobalPosition + new Vector2(step.X, 0f);
		if (IsWalkable(horizontal))
		{
			GlobalPosition = horizontal;
		}

		var vertical = GlobalPosition + new Vector2(0f, step.Y);
		if (IsWalkable(vertical))
		{
			GlobalPosition = vertical;
		}
	}

	private bool IsWalkable(Vector2 globalPosition)
	{
		var cell = map.LocalToMap(map.ToLocal(globalPosition));
		var data = map.GetCellTileData(cell);
		var polygon = data?.GetNavigationPolygon(0);

		return polygon != null && polygon.GetPolygonCount() > 0;
	}
}
