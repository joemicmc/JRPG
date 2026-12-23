using Godot;
using JRPG.Game.Extensions;
using JRPG.Game.Messages;

namespace JRPG.Game.Entities.World;

public partial class Actor : Sprite2D
{
	private const string MaskShaderPath = "res://Shaders/Mask.gdshader";

	private Rid navigationMap;

	[Export]
	public float Speed { get; set; } = 100f;

	[Export]
	public float Width { get; set; } = 3f;

	public override void _Ready()
	{
		SetProcess(false);
		this.Subscribe<MapReady>(OnMapReady);

		navigationMap = GetWorld2D().NavigationMap;
	}

	public override void _Process(double delta)
	{
		var input = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		var direction = input.Normalized();
		var step = direction * Speed * (float)delta;
		var target = GlobalPosition + step;
		GlobalPosition = NavigationServer2D.MapGetClosestPoint(navigationMap, target);
	}

	private void OnMapReady(MapReady mapReady)
	{
		var maskMaterial = new ShaderMaterial { Shader = GD.Load<Shader>(MaskShaderPath) };
		maskMaterial.SetShaderParameter("mask", mapReady.Mask);
		maskMaterial.SetShaderParameter("mask_origin", mapReady.MaskOrigin);
		maskMaterial.SetShaderParameter("mask_size", mapReady.MaskSize);
		Material = maskMaterial;
		SetProcess(true);
	}
}
