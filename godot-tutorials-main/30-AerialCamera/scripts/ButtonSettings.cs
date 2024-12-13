using Godot;
using System;

public partial class ButtonSettings : Button
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var button = GetNode<Button>("ButtonSettings");
        button.Pressed += _on_pressed;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void _on_pressed(){
		Global global = (Global)GetNode("/root/Global");
        global.ShowParam();
        global.HideMenu(); 
	}
}
