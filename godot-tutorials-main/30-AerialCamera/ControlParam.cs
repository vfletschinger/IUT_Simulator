using Godot;
using System;

public partial class ControlParam : Control
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var style = new StyleBoxFlat();
        style.BgColor = new Color(0.5f, 0.5f, 0.5f, 1.0f);
        AddThemeStyleboxOverride("panel", style);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
