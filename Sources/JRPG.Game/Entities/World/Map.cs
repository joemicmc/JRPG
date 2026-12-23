using Godot;
using JRPG.Game.Extensions;
using JRPG.Game.Messages;

namespace JRPG.Game.Entities.World;

public partial class Map : TileMapLayer
{
	private const string MaskAtlasPath = "res://Content/Tilesets/Dungeon/Dungeon_Mask_RoomAtlas.png"; // TODO: Needs to come from some sort of resource.

	private Rid navigationMap;

	private Image maskAtlas;

	public Texture2D Mask { get; private set; }

	public Vector2 MaskOrigin { get; private set; }

	public Vector2 MaskSize { get; private set; }

	public override void _Ready()
	{
		maskAtlas = GD.Load<Texture2D>(MaskAtlasPath).GetImage();
		BuildMask();

		navigationMap = GetWorld2D().NavigationMap;

		NavigationServer2D.MapChanged += OnNavigationMapChanged;
	}

	public override void _ExitTree()
	{
		NavigationServer2D.MapChanged -= OnNavigationMapChanged;
	}

	private void OnNavigationMapChanged(Rid changedMap)
	{
		if (changedMap != navigationMap || !IsNavigationPopulated())
		{
			return;
		}

		NavigationServer2D.MapChanged -= OnNavigationMapChanged;

		this.Publish(new MapReady { Mask = Mask, MaskOrigin = MaskOrigin, MaskSize = MaskSize });
	}

	private bool IsNavigationPopulated()
	{
		foreach (var cell in GetUsedCells())
		{
			var probe = ToGlobal(MapToLocal(cell));
			var closest = NavigationServer2D.MapGetClosestPoint(navigationMap, probe);

			if (closest != Vector2.Zero && closest.DistanceTo(probe) <= 32f)
			{
				return true;
			}
		}

		return false;
	}

	private Rect2 GetCellDestination(Vector2I cell)
	{
		var source = (TileSetAtlasSource)TileSet.GetSource(GetCellSourceId(cell));
		var regionSize = (Vector2)source.TextureRegionSize;
		var textureOrigin = (Vector2)GetCellTileData(cell).TextureOrigin;
		return new Rect2(MapToLocal(cell) - (regionSize / 2f) - textureOrigin, regionSize);
	}

	private void BuildMask()
	{
		var cells = GetUsedCells();
		var bounds = GetCellDestination(cells[0]);

		foreach (var cell in cells)
		{
			bounds = bounds.Merge(GetCellDestination(cell));
		}

		var origin = new Vector2I(Mathf.FloorToInt(bounds.Position.X), Mathf.FloorToInt(bounds.Position.Y));
		var size = new Vector2I(Mathf.CeilToInt(bounds.End.X) - origin.X, Mathf.CeilToInt(bounds.End.Y) - origin.Y);
		var mask = Image.CreateEmpty(size.X, size.Y, false, Image.Format.Rgba8);

		foreach (var cell in cells)
		{
			var source = (TileSetAtlasSource)TileSet.GetSource(GetCellSourceId(cell));
			var sourceRect = new Rect2I(GetCellAtlasCoords(cell) * source.TextureRegionSize, source.TextureRegionSize);
			var destination = GetCellDestination(cell).Position;
			var offset = new Vector2I(Mathf.FloorToInt(destination.X) - origin.X, Mathf.FloorToInt(destination.Y) - origin.Y);
			mask.BlendRect(maskAtlas, sourceRect, offset);
		}

		Mask = ImageTexture.CreateFromImage(mask);
		MaskOrigin = ToGlobal((Vector2)origin);
		MaskSize = size;
	}
}
