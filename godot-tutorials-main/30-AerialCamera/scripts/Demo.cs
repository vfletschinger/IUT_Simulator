using Godot;
using System;
using System.Collections.Generic;


public partial class Demo : Node3D
{
	// Variables
	public PackedScene UiScene = ResourceLoader.Load<PackedScene>("res://30-AerialCamera/interface.tscn");

	private Control _uiInstance; // Correction : Utilisation de Control au lieu de CanvasLayer
	private Label tourLabel;
	private int tour = 1;
	private int niveau = 1;
	private Dictionary<int, List<string>> levelBuildings = new Dictionary<int, List<string>>
	{
		{ 1, new List<string> { "INFORMATIQUE" } },
		{ 2, new List<string> { "INFORMATIQUE", "GC" } },
		{ 3, new List<string> { "INFORMATIQUE", "GC", "CENTRAL" } },
		{ 4, new List<string> { "INFORMATIQUE", "GC", "CENTRAL", "TC" } },
		{ 5, new List<string> { "INFORMATIQUE", "GC", "CENTRAL", "TC", "CHIMIE" } },
	};

	public override void _Ready()
	{
		// Vérifie que la scène d'interface existe
		if (UiScene != null)
		{
			// Instancier la scène
			_uiInstance = UiScene.Instantiate<Control>();

			// Ajouter l'interface comme enfant de la scène actuelle
			AddChild(_uiInstance);

			// Positionnement pour s'assurer qu'elle est visible au premier plan
			_uiInstance.Visible = true;

			// Ajoute les Labels au singleton
			Global global = (Global)GetNode("/root/Global");
			var label1 = _uiInstance.GetNode<Label>("CanvasLayer/Panel/Titre");
			var label2 = _uiInstance.GetNode<Label>("CanvasLayer/Panel/Texte1");
			tourLabel = GetNode<Label>("ControlTour/Niveau");

			global.AddLabel("Titre", label1);
			global.AddLabel("Texte1", label2);
			UpdateTour();
			UpdateBuildingInteractivity();
		}
		else
		{
			GD.PrintErr("Impossible de charger la scène d'interface !");
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	// Exemple de fonction pour afficher ou masquer l'interface
	public void ToggleUI(bool isVisible)
	{
		if (_uiInstance != null)
		{
			_uiInstance.Visible = isVisible;
		}
	}


	public void NextLevel()
	{
		tour ++; 
		UpdateTour();
		UpdateBuildingInteractivity();
	}

	private void UpdateTour()
	{
		niveau = getNiveau();
		tourLabel.Text = "LVL : " + niveau.ToString() + " / Tour : " + tour.ToString();
	}

	private int getNiveau(){
		if (tour >= 1 && tour <= 3) return 1;
		if (tour >= 4 && tour <= 6) return 2;
		if (tour >= 7 && tour <= 9) return 3;
		if (tour >= 10 && tour <= 12) return 4;
		if (tour >= 13 && tour <= 15) return 5;
		return 69; 
	}

	private void UpdateBuildingInteractivity()
	{
		GD.Print("UpdateBuildingInteractivity Level : " + niveau.ToString());
		var CITY = GetNode<Node3D>("CITY");
		if (CITY != null)
		{
			foreach (Node child in CITY.GetChildren())
			{
				if (child is Node3D building)
				{
					var area = building.GetNode<Area3D>("Area3D");
					if (area != null)
					{
						GD.Print("Area3D FOUND for building: " + building.Name + " , Cliquable : " + levelBuildings[niveau].Contains(building.Name).ToString()) ;
						area.SetBlockSignals(!levelBuildings[niveau].Contains(building.Name));
					}
					else
					{
						GD.Print("Area3D not found for building: " + building.Name);
					}
				}
			}
		}
		else
		{
			GD.Print("CITY node not found");
		}
	}
	

	public void _on_next_tour_pressed()
	{
		NextLevel();
		GD.Print("eurebuorvpib");
	}
}
