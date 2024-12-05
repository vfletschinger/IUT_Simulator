using Godot;
using System;
using System.Collections.Generic;

public partial class Global : Node
{
    private PackedScene menuScenePacked;
    private Node menuInstance;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        // Charger la scène (si nécessaire)
        menuScenePacked = (PackedScene)ResourceLoader.Load("res://30-AerialCamera/menu.tscn");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	//Faire un tableau global pour stocker les labels et y accéder de partout facilement
	public Dictionary<string, Label> Labels { get; private set; } = new Dictionary<string, Label>();

    public void AddLabel(string key, Label label)
    {
        if (!Labels.ContainsKey(key))
        {
            Labels[key] = label;
        }
    }

    public Label GetLabel(string key)
    {
        return Labels.ContainsKey(key) ? Labels[key] : null;
    }


    public void ShowMenu()
    {
        if (menuInstance == null)
        {
            // Instancier et afficher le menu
            menuInstance = menuScenePacked.Instantiate();
            GetTree().Root.AddChild(menuInstance);
        }
    }

    public void HideMenu()
    {
        if (menuInstance != null)
        {
            // Supprimer le menu de l'arbre
            menuInstance.QueueFree();
            menuInstance = null;
        }
    }

}
