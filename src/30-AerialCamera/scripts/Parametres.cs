using Godot;
using System;

public partial class Parametres : Node2D
{

	private ProgressBar progressBar;
	private int sonValue; 

	private Global global; 

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		progressBar = GetNode<ProgressBar>("Control/ProgressBar");
		global = (Global)GetNode("/root/Global");
		progressBar.Value = global.getSonValue();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	///<summary>
	///ferme la scène de paramètres
	///</summary>
	private void _on_button_back_pressed(){
        global.HideParametres(); 
	}

	///<summary>
	///baisse le volume de la musique
	///</summary>
	private void _on_button_sound_less_pressed(){
		global.setSonValueDown(2);
		progressBar.Value = global.getSonValue();
	}

	///<summary>
	///augmente le volume de la musique
	///</summary>
	private void _on_button_sound_more_pressed(){
		global.setSonValueUp(2);
		progressBar.Value = global.getSonValue();
	}

	private void _on_button_on_pressed(){
		
	}
}
