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
		progressBar = GetNode<ProgressBar>("Control/Panel_Main/ProgressBar");
		global = (Global)GetNode("/root/Global");
		progressBar.Value = global.getSonValue();
		if (progressBar.Value == 0){
			CheckButton btn = GetNode<CheckButton>("Control/Panel_Main/CheckButton");
			btn.SetPressed(false);
		}
		else{
			CheckButton btn = GetNode<CheckButton>("Control/Panel_Main/CheckButton");
			btn.SetPressed(true);
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		double volumeDb = Mathf.Lerp(0f, -80f, Mathf.Pow(1f - (progressBar.Value / 100f), 1.5f));
		global._audioPlayer.VolumeDb = (float)volumeDb;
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
		global.setSonValueDown(5);
		progressBar.Value = global.getSonValue();
		if (progressBar.Value == 0){
			global._audioPlayer.Stop();
			CheckButton btn = GetNode<CheckButton>("Control/Panel_Main/CheckButton");
			btn.SetPressed(false);
		}
	}

	///<summary>
	///augmente le volume de la musique
	///</summary>
	private void _on_button_sound_more_pressed(){
		global.setSonValueUp(5);
		progressBar.Value = global.getSonValue();
		if(!global._audioPlayer.Playing){
			global._audioPlayer.Play();
			CheckButton btn = GetNode<CheckButton>("Control/Panel_Main/CheckButton");
			btn.SetPressed(true);
		}
	}

	private void _on_button_on_pressed(){
		if(progressBar.Value == 0){
			global.setSonValue(100);
			progressBar.Value = global.getSonValue();
			global._audioPlayer.Play();
		}
		else{
			global.setSonValue(0);
			progressBar.Value = global.getSonValue();
			global._audioPlayer.Stop();
		}
	}
}
