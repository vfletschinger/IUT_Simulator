using Godot;
using System;

public partial class ButtonResume : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var buttonStart = GetNode<Button>("VBoxContainer/ButtonResume");
        buttonStart.Pressed += _on_button_start_pressed;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void _on_button_start_pressed(){
		Global global = (Global)GetNode("/root/Global");
        global.HideMenu(); 
	}

	private void _on_bouton_start_explication_pressed(){
		Global global = (Global)GetNode("/root/Global");
        global.showExplication1(); 
	}

	private void _on_button_licence_pressed(){
        Global global = (Global)GetNode("/root/Global");
        global.showLicence(); 
    }
}
