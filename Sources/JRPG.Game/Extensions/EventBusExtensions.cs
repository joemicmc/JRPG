using Godot;

namespace JRPG.Game.Extensions;

public static class EventBusExtensions
{
	public static void Publish<T>(this Node node, T message)
	{
		EventBus.Instance.Publish(message);
	}

	public static void Subscribe<T>(this Node node, Action<T> handler)
	{
		EventBus.Instance.Subscribe(node, handler);
	}
}
