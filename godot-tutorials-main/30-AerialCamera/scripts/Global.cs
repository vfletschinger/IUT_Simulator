using Godot;
using System;
using System.Collections.Generic;

public partial class Global : Node
{
    private PackedScene menuScenePacked;
    private PackedScene paramScenePacked;
    private Node menuInstance;
    private Node paramInstance;

    public int[] eleves = {98,103,101,112,90};
    public int[] enseignants = {30,25,23,35,28};
    public int[] reputation = {45,60,48,73,51};
    public int[] etat_general = {30,40,32,42,48};
    public int[] taux_reussite = {70,66,62,79,75};
    public int gain = 0;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        // Charger la scène (si nécessaire)
        menuScenePacked = (PackedScene)ResourceLoader.Load("res://30-AerialCamera/menu.tscn");
        paramScenePacked = (PackedScene)ResourceLoader.Load("res://30-AerialCamera/parametres.tscn");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public void ShowMenu()
    {
        if (menuInstance == null)
        {
            menuInstance = menuScenePacked.Instantiate();
            GetTree().Root.AddChild(menuInstance);
        }
    }

    public void ShowParam()
    {
        if (paramInstance == null)
        {
            paramInstance = paramScenePacked.Instantiate();
            GetTree().Root.AddChild(paramInstance);
        }
    }

    public void HideMenu()
    {
        if (menuInstance != null)
        {
            menuInstance.QueueFree();
            menuInstance = null;
        }
    }

    public void HideParametres()
    {
        if (paramInstance != null)
        {
            paramInstance.QueueFree();
            paramInstance = null;
        }
    }
}
