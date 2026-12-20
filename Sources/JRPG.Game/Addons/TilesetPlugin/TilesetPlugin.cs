using Godot;
using FileAccess = Godot.FileAccess;

namespace JRPG.Game.Addons;

[Tool]
public partial class TilesetPlugin : EditorPlugin
{
	private const string TilesetsFolder = "res://Content/Tilesets";

	private const string RoomSuffix = "Room";

	private const string TextureExtension = ".png";

	private const double CheckIntervalSeconds = 1.0;

	private const int TileSize = 16;

	private const int SourceColumns = 8;

	// Source tile reference numbers (1-based, row-major, 8 per row). Zero is left transparent.
	private static readonly int[,] RoomLayout =
	{
		{ 1, 2, 3, 4, 5, 3, 3, 7, 2, 6, 3, 4 },
		{ 9, 10, 11, 12, 13, 11, 11, 15, 10, 14, 11, 12 },
		{ 17, 21, 22, 23, 22, 29, 30, 22, 18, 19, 19, 20 },
		{ 0, 5, 6, 7, 5, 7, 5, 7, 0, 7, 0, 5 },
		{ 0, 13, 14, 15, 13, 15, 13, 15, 0, 15, 0, 13 },
		{ 17, 21, 22, 23, 18, 19, 19, 20, 18, 30, 0, 30 },
		{ 0, 5, 6, 7, 0, 0, 0, 0, 7, 0, 5, 0 },
		{ 0, 13, 14, 15, 0, 0, 0, 0, 15, 0, 13, 0 },
		{ 25, 26, 27, 28, 21, 29, 30, 23, 29, 19, 29, 20 },
		{ 1, 2, 3, 4, 6, 7, 5, 6, 0, 0, 0, 0 },
		{ 9, 10, 11, 12, 14, 15, 13, 14, 0, 0, 0, 0 },
		{ 25, 26, 27, 28, 30, 27, 27, 29, 26, 27, 22, 28 },
	};

	private double elapsedSeconds;

	public override void _EnterTree()
	{
		SetProcess(true);
		CreateMissingRooms();
	}

	public override void _Process(double delta)
	{
		elapsedSeconds += delta;
		if (elapsedSeconds < CheckIntervalSeconds)
		{
			return;
		}

		elapsedSeconds = 0;
		CreateMissingRooms();
	}

	private static void CreateMissingRooms()
	{
		using var folder = DirAccess.Open(TilesetsFolder);
		if (folder == null)
		{
			return;
		}

		var roomsCreated = false;
		foreach (var fileName in folder.GetFiles())
		{
			if (!IsSourceTexture(fileName))
			{
				continue;
			}

			var sourcePath = $"{TilesetsFolder}/{fileName}";
			var roomPath = $"{TilesetsFolder}/{GetRoomFileName(fileName)}";
			if (!SyncRoom(sourcePath, roomPath))
			{
				continue;
			}

			roomsCreated = true;
		}

		if (roomsCreated)
		{
			var fileSystem = EditorInterface.Singleton.GetResourceFilesystem();
			fileSystem.CallDeferred(EditorFileSystem.MethodName.ScanSources);
		}
	}

	// Rooms are named <name>Room.png, so they are skipped to avoid creating <name>RoomRoom.png.
	private static bool IsSourceTexture(string fileName)
	{
		return fileName.EndsWith(TextureExtension, StringComparison.OrdinalIgnoreCase)
			&& !fileName.EndsWith(RoomSuffix + TextureExtension, StringComparison.OrdinalIgnoreCase);
	}

	private static string GetRoomFileName(string fileName)
	{
		var baseName = fileName[..^TextureExtension.Length];
		return $"{baseName}{RoomSuffix}{TextureExtension}";
	}

	private static byte[] BuildRoomBytes(string sourcePath)
	{
		var source = Image.LoadFromFile(ProjectSettings.GlobalizePath(sourcePath));
		if (source == null)
		{
			return Array.Empty<byte>();
		}

		source.Convert(Image.Format.Rgba8);
		var room = Image.CreateEmpty(RoomLayout.GetLength(1) * TileSize, RoomLayout.GetLength(0) * TileSize, false, Image.Format.Rgba8);
		for (var row = 0; row < RoomLayout.GetLength(0); row++)
		{
			for (var column = 0; column < RoomLayout.GetLength(1); column++)
			{
				var reference = RoomLayout[row, column];
				if (reference == 0)
				{
					continue;
				}

				var index = reference - 1;
				var sourceRect = new Rect2I((index % SourceColumns) * TileSize, (index / SourceColumns) * TileSize, TileSize, TileSize);
				room.BlitRect(source, sourceRect, new Vector2I(column * TileSize, row * TileSize));
			}
		}

		return room.SavePngToBuffer();
	}

	// Returns true when the room file was written. Comparing bytes avoids missing edits that share a modified-time second.
	private static bool SyncRoom(string sourcePath, string roomPath)
	{
		var roomBytes = BuildRoomBytes(sourcePath);
		if (roomBytes.Length == 0)
		{
			return false;
		}

		if (FileAccess.FileExists(roomPath) && roomBytes.AsSpan().SequenceEqual(FileAccess.GetFileAsBytes(roomPath)))
		{
			return false;
		}

		using var file = FileAccess.Open(roomPath, FileAccess.ModeFlags.Write);
		if (file == null)
		{
			GD.PushError($"TilesetPlugin: could not write {roomPath}.");
			return false;
		}

		file.StoreBuffer(roomBytes);
		return true;
	}
}
