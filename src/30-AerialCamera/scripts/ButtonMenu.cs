using Godot;
using System;

public partial class ButtonMenu : Button
{
	private PackedScene menuScenePacked;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
        var buttonMenu = GetNode<Button>("VBoxContainer/ButtonMenu");
        buttonMenu.Pressed += _on_pressed;
    }

    /// <summary>
    /// Appelle la fonction showMenu inclus dans global lorsque le bouton est pressed
    /// </summary>
    private void _on_pressed()
    {
        Global global = (Global)GetNode("/root/Global");
        global.ShowMenu(); // Affiche le menu
        
    }


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
