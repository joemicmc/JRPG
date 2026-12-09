using Godot;

namespace JRPG.Godot;

public partial class AudioManager : Node
{
	private AudioStreamPlayer _glitchSfx;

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

	public void PlayGlitch()
	{
		if (_glitchSfx == null)
		{
			return;
		}

		_glitchSfx.Play();
	}
}
