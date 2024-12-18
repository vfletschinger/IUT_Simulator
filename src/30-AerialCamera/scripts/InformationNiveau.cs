using Godot;
using System;

public partial class InformationNiveau : Node2D
{
	private Label titre;
	private int niveau; 

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		titre = GetNode<Label>("Control/TitreInfoNiveau");
		Global global = (Global)GetNode("/root/Global");
		niveau = global.getNiveau();
		titre.Text = "Recap du niveau " + niveau + ": ";
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void _on_buttuon_skip_info_niveau_pressed()
	{
		Global global = (Global)GetNode("/root/Global");
		global.HideInformationNiveau(); 
	}
}
