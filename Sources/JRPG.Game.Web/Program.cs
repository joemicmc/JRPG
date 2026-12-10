using GodotPlugins.Game;

internal static class Program
{
	private static int Main(string[] args)
	{
		twodog.Engine.RegisterWebPluginsInitializer(TwoDogWebBoot.PluginsInitializer());

		var engine = new twodog.Engine("JRPG.Game", args: args);
		engine.Start();
		engine.Run();

		return 0;
	}
}
