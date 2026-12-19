using Godot;
using JRPG.Game.Extensions;
using JRPG.Game.Messages;

namespace JRPG.Game.Singletons;

public partial class AudioManager : Node
{
	private bool _hasUserGesture;

	private AudioStreamPlayer _sfx;

	public static AudioManager Instance { get; private set; }

	public override void _Ready()
	{
		Instance ??= this;

		_sfx = new AudioStreamPlayer
		{
			Name = "Sfx",
			Bus = "Master",
		};

		AddChild(_sfx);

		this.Subscribe<PlaySound>(OnPlaySound);
	}

	public override void _Input(InputEvent inputEvent)
	{
		if (inputEvent is InputEventMouseButton { Pressed: true } or InputEventKey { Pressed: true })
		{
			_hasUserGesture = true;
		}
	}

	private void OnPlaySound(PlaySound playSound)
	{
		if (OS.HasFeature("web") && !_hasUserGesture)
		{
			return;
		}

		_sfx.Stream = GD.Load<AudioStream>($"res://Content/Sounds/{playSound.Name}.wav");
		_sfx.Play();
	}
}
