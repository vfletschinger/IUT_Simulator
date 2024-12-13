using Godot;
using System;

public partial class Parametres : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var buttonBack = GetNode<Button>("VBoxContainer/ButtonBack");
        buttonBack.Pressed += _on_button_back_pressed;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void _on_button_back_pressed(){
		Global global = (Global)GetNode("/root/Global");
        global.HideParametres(); 
	}
}
