using System.Diagnostics;
using Godot;

namespace JRPG.Game.Singletons;

public partial class TraceInitializer : Node
{
	public override void _EnterTree()
	{
		base._EnterTree();

		if (!Trace.Listeners
			.OfType<DefaultTraceListener>()
			.Any())
		{
			Trace.Listeners.Add(new DefaultTraceListener());
		}
	}
}
