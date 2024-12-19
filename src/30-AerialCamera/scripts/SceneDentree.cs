using Godot;
using System;

public partial class SceneDentree : Node2D
{
	// Called when the node enters the scene tree for the first time.

    ///<summary>
    /// récupère le bouton permettant de lancer le jeu et connecte le signal d'appui à la méthode correspondante
    ///</summary>
	public override void _Ready()
	{
		var buttonStart = GetNode<Button>("VBoxContainer/ButtonStart");
        buttonStart.Pressed += _on_button_start_pressed;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    ///<summary>
    ///récupère et instancie la scène principale
    ///</summary>
	private void _on_button_start_pressed() {
        string scenePath = "res://30-AerialCamera/demo.tscn";
        // Vérifie si la scène existe
        if (ResourceLoader.Exists(scenePath))
        {
            GD.Print($"Chargement de la scène : {scenePath}");
            GetTree().ChangeSceneToFile(scenePath);
        }
        else
        {
            GD.PrintErr($"Erreur : La scène '{scenePath}' n'existe pas.");
        }
	}

    ///<summary>
    /// ouvre la scène Paramètres
    ///</summary>
    private void _on_button_param_pressed() {
        Global global = (Global)GetNode("/root/Global");
        global.ShowParam();
	}
    
    ///<summary>
    /// ouvre la scène d'explications
    ///</summary>
    private void _on_bouton_start_explication_pressed(){
		Global global = (Global)GetNode("/root/Global");
        global.showExplication1(); 
	}

    ///<summary>
    ///ouvre la scène qui affiche la licence de jeu
    ///</summary>
    private void _on_button_licence_pressed(){
        Global global = (Global)GetNode("/root/Global");
        global.showLicence(); 
    }
}
