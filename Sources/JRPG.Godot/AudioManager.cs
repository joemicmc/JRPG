using Godot;

namespace JRPG.Godot;

public partial class AudioManager : Node
{
	private AudioStreamPlayer _glitchSfx;
	private bool _hasUserGesture;

	public static AudioManager Instance { get; private set; }

	public override void _Ready()
	{
		Instance ??= this;

		_glitchSfx = new AudioStreamPlayer
		{
			Name = "GlitchSfx",
			Bus = "Master",
			Stream = GD.Load<AudioStream>("res://Content/Sounds/Glitch.wav"),
		};

		AddChild(_glitchSfx);
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton { Pressed: true } or InputEventKey { Pressed: true })
		{
			_hasUserGesture = true;
		}
	}

	public void PlayGlitch()
	{
		if (_glitchSfx == null || (OS.HasFeature("web") && !_hasUserGesture))
		{
			return;
		}

		_glitchSfx.Play();
	}
}
