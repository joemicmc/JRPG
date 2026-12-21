using Godot;
using FileAccess = Godot.FileAccess;

namespace JRPG.Game.Addons;

[Tool]
public partial class TilesetPlugin : EditorPlugin
{
	private const string TilesetsFolder = "res://Content/Tilesets";

	private const string AsepriteSettingPath = "jrpg/aseprite/executable_path";

	private const string DefaultAsepritePath = @"D:\SteamLibrary\steamapps\common\Aseprite\Aseprite.exe";

	private const string AsepriteExtension = ".aseprite";

	private const string RoomAtlasSuffix = "_RoomAtlas";

	private const string TextureExtension = ".png";

	private const int TileSize = 32;

	private const int SourceColumns = 8;

	private const double CheckIntervalSeconds = 1.0;

	// Source tile reference numbers. Zero is transparent.
	private static readonly int[,] RoomAtlasLayout =
	{
		{ 1, 2, 3, 4, 5, 3, 3, 7, 2, 6, 3, 4 },
		{ 9, 10, 11, 12, 14, 21, 22, 14, 10, 11, 11, 12 },
		{ 0, 5, 6, 7, 5, 7, 5, 7, 0, 7, 0, 5 },
		{ 9, 13, 14, 15, 10, 11, 11, 12, 10, 22, 0, 22 },
		{ 0, 5, 6, 7, 0, 0, 0, 0, 7, 0, 5, 0 },
		{ 17, 18, 19, 20, 13, 21, 22, 15, 21, 11, 21, 12 },
		{ 1, 2, 3, 4, 6, 7, 5, 6, 0, 0, 0, 0 },
		{ 17, 18, 19, 20, 22, 19, 19, 21, 18, 19, 14, 20 },
	};

	private readonly Dictionary<string, ulong> asepriteModifiedTimes = [];

	private double elapsedSeconds;

	public override void _EnterTree()
	{
		RegisterAsepriteSetting();
		SetProcess(true);
		SyncTilesets();
	}

	public override void _Process(double delta)
	{
		elapsedSeconds += delta;
		if (elapsedSeconds < CheckIntervalSeconds)
		{
			return;
		}

		elapsedSeconds = 0;
		SyncTilesets();
	}

	private static void RegisterAsepriteSetting()
	{
		var editorSettings = EditorInterface.Singleton.GetEditorSettings();
		if (editorSettings.HasSetting(AsepriteSettingPath))
		{
			return;
		}

		editorSettings.SetSetting(AsepriteSettingPath, DefaultAsepritePath);
	}

	private static List<string> GetFilePaths(string folderPath)
	{
		var filePaths = new List<string>();
		using var folder = DirAccess.Open(folderPath);
		if (folder == null)
		{
			return filePaths;
		}

		foreach (var directoryName in folder.GetDirectories())
		{
			filePaths.AddRange(GetFilePaths($"{folderPath}/{directoryName}"));
		}

		foreach (var fileName in folder.GetFiles())
		{
			filePaths.Add($"{folderPath}/{fileName}");
		}

		return filePaths;
	}

	private static bool IsAsepriteFile(string filePath)
	{
		return filePath.EndsWith(AsepriteExtension, StringComparison.OrdinalIgnoreCase);
	}

	private static void ExportLayers(string asepritePath)
	{
		var editorSettings = EditorInterface.Singleton.GetEditorSettings();
		var executable = editorSettings
			.GetSetting(AsepriteSettingPath)
			.AsString();

		if (!FileAccess.FileExists(executable))
		{
			GD.PushError($"TilesetPlugin: Aseprite was not found at {executable}. Set {AsepriteSettingPath} in the editor settings.");
			return;
		}

		var folderPath = asepritePath[..asepritePath.LastIndexOf('/')];
		var baseName = asepritePath[(folderPath.Length + 1)..^AsepriteExtension.Length];
		var outputTemplate = $"{ProjectSettings.GlobalizePath(folderPath)}/{baseName}_{{layer}}.png";
		var arguments = new[] { "-b", ProjectSettings.GlobalizePath(asepritePath), "--all-layers", "--split-layers", "--save-as", outputTemplate };
		var exitCode = OS.Execute(executable, arguments);

		if (exitCode != 0)
		{
			GD.PushError($"TilesetPlugin: Aseprite export failed for {asepritePath} with exit code {exitCode}.");
		}
	}

	private static bool CreateMissingAtlases(List<string> filePaths)
	{
		var asepritePrefixes = filePaths
			.Where(IsAsepriteFile)
			.Select(filePath => filePath[..^AsepriteExtension.Length] + "_")
			.ToList();

		var atlasesCreated = false;
		foreach (var texturePath in filePaths)
		{
			if (!IsLayerExport(texturePath, asepritePrefixes))
			{
				continue;
			}

			if (!SyncAtlas(texturePath, GetAtlasPath(texturePath)))
			{
				continue;
			}

			atlasesCreated = true;
		}

		return atlasesCreated;
	}

	private static bool IsLayerExport(string filePath, List<string> asepritePrefixes)
	{
		return filePath.EndsWith(TextureExtension, StringComparison.OrdinalIgnoreCase)
			&& !filePath.EndsWith(RoomAtlasSuffix + TextureExtension, StringComparison.OrdinalIgnoreCase)
			&& asepritePrefixes.Any(prefix => filePath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
	}

	private static string GetAtlasPath(string texturePath)
	{
		return $"{texturePath[..^TextureExtension.Length]}{RoomAtlasSuffix}{TextureExtension}";
	}

	private static byte[] BuildAtlasBytes(string sourcePath)
	{
		var source = Image.LoadFromFile(ProjectSettings.GlobalizePath(sourcePath));
		if (source == null)
		{
			return [];
		}

		source.Convert(Image.Format.Rgba8);
		var atlas = Image.CreateEmpty(RoomAtlasLayout.GetLength(1) * TileSize, RoomAtlasLayout.GetLength(0) * TileSize, false, Image.Format.Rgba8);
		for (var row = 0; row < RoomAtlasLayout.GetLength(0); row++)
		{
			for (var column = 0; column < RoomAtlasLayout.GetLength(1); column++)
			{
				var reference = RoomAtlasLayout[row, column];
				if (reference == 0)
				{
					continue;
				}

				var index = reference - 1;
				var sourceRect = new Rect2I((index % SourceColumns) * TileSize, (index / SourceColumns) * TileSize, TileSize, TileSize);
				atlas.BlitRect(source, sourceRect, new Vector2I(column * TileSize, row * TileSize));
			}
		}

		return atlas.SavePngToBuffer();
	}

	private static bool SyncAtlas(string sourcePath, string atlasPath)
	{
		var atlasBytes = BuildAtlasBytes(sourcePath);
		if (atlasBytes.Length == 0)
		{
			return false;
		}

		if (FileAccess.FileExists(atlasPath) && atlasBytes.AsSpan().SequenceEqual(FileAccess.GetFileAsBytes(atlasPath)))
		{
			return false;
		}

		using var file = FileAccess.Open(atlasPath, FileAccess.ModeFlags.Write);
		if (file == null)
		{
			GD.PushError($"TilesetPlugin: could not write {atlasPath}.");
			return false;
		}

		file.StoreBuffer(atlasBytes);
		return true;
	}

	private void SyncTilesets()
	{
		var exported = ExportChangedAsepriteFiles(GetFilePaths(TilesetsFolder));
		var atlasesCreated = CreateMissingAtlases(GetFilePaths(TilesetsFolder));
		if (!exported && !atlasesCreated)
		{
			return;
		}

		var fileSystem = EditorInterface.Singleton.GetResourceFilesystem();
		fileSystem.CallDeferred(EditorFileSystem.MethodName.ScanSources);
	}

	private bool ExportChangedAsepriteFiles(List<string> filePaths)
	{
		var exported = false;
		foreach (var filePath in filePaths)
		{
			if (!IsAsepriteFile(filePath))
			{
				continue;
			}

			var modifiedTime = FileAccess.GetModifiedTime(filePath);
			if (asepriteModifiedTimes.TryGetValue(filePath, out var knownTime) && knownTime == modifiedTime)
			{
				continue;
			}

			asepriteModifiedTimes[filePath] = modifiedTime;
			ExportLayers(filePath);
			exported = true;
		}

		return exported;
	}
}
