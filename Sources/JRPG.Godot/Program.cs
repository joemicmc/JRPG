using System.Diagnostics;
using Godot;

namespace JRPG.Godot;

public partial class Program : Node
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
