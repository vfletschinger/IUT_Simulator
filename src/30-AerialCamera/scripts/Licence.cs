using Godot;
using System;

public partial class Licence : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

/// <summary>
/// ferme la fenêtre sur appui du bouton "quitter", en utilisant la méthode globale HideLicence() qui supprime l'instance de la scène si elle existe
/// </summary>

	private void _on_button_exit_pressed(){
		Global global = (Global)GetNode("/root/Global");
		global.HideLicence();
	}
}
