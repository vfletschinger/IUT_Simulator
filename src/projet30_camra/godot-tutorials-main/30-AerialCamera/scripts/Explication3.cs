using Godot;
using System;

public partial class Explication3 : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void _on_button_skip_pressed(){
		Global global = (Global)GetNode("/root/Global");
		global.HideExplication3();
	}

	private void _on_button_next_explication_pressed(){
		Global global = (Global)GetNode("/root/Global");
		global.HideExplication3();
		global.showExplication2();
	}
}
