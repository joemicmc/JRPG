using System.Diagnostics;
using Godot;

namespace JRPG.Godot;

public partial class Program : Node
{
	public override async void _Ready()
	{
		base._Ready();

		if (!Trace.Listeners
			.OfType<DefaultTraceListener>()
			.Any())
		{
			Trace.Listeners.Add(new DefaultTraceListener());
		}
	}
}
