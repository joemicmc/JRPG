using Godot;
using JRPG.Game.Messages;

namespace JRPG.Game.Singletons;

public partial class EventBus : Node
{
	private readonly Dictionary<Type, List<Subscription>> _handlers = [];

	public static EventBus Instance { get; private set; }

	public override void _Ready()
	{
		Instance ??= this;
	}

	public void Subscribe<T>(Node owner, Action<T> handler)
	{
		AddSubscription<T>(owner, handler);
	}

	public void Subscribe<T>(Node owner, Action handler)
	{
		AddSubscription<T>(owner, handler);
	}

	public void Unsubscribe<T>(Action<T> handler)
	{
		if (_handlers.TryGetValue(typeof(T), out var list))
		{
			list.RemoveAll(subscription => subscription.Handler.Equals(handler));
		}
	}

	public void Publish<T>(T message)
	{
		if (!_handlers.TryGetValue(typeof(T), out var list))
		{
			return;
		}

		list.RemoveAll(IsDisposed);

		// Copy so handlers may subscribe or unsubscribe while being invoked.
		foreach (var subscription in list.ToArray())
		{
			if (IsDisposed(subscription))
			{
				continue;
			}

			if (subscription.Handler is Action<T> handler)
			{
				handler(message);
			}
			else
			{
				((Action)subscription.Handler)();
			}
		}
	}

	private static bool IsDisposed(Subscription subscription)
	{
		return !GodotObject.IsInstanceValid(subscription.Owner) || subscription.Owner.IsQueuedForDeletion();
	}

	private void AddSubscription<T>(Node owner, Delegate handler)
	{
		if (!_handlers.TryGetValue(typeof(T), out var list))
		{
			list = [];
			_handlers[typeof(T)] = list;
		}

		list.Add(new Subscription { Owner = owner, Handler = handler });
	}
}
