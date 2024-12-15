using Godot;
using System;

public partial class Parametres : Node2D
{

	private ProgressBar progressBar;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		progressBar = GetNode<ProgressBar>("Control/ProgressBar");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void _on_button_back_pressed(){
		Global global = (Global)GetNode("/root/Global");
        global.HideParametres(); 
	}

	private void _on_button_sound_less_pressed(){
		progressBar.Value -= 2;
	}

	private void _on_button_sound_more_pressed(){
		progressBar.Value += 2;
	}

	private void _on_button_on_pressed(){
		
	}
}
