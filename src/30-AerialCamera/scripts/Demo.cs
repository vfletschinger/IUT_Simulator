using Godot;
using System;
using System.Collections.Generic;


public partial class Demo : Node3D
{
	// Variables
	private Label tourLabel;
	private int tour = 1;
	private int niveau = 1;
	private int batUnlock = 1;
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
		tourLabel = GetNode<Label>("ControlTour/Niveau");
		UpdateTour();
		UpdateBuildingInteractivity();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void NextLevel()
	{
		tour ++; 
		UpdateTour();
		UpdateBuildingInteractivity();
	}

	private void UpdateTour()
	{
		niveau = getNiveau(niveau);
		int tourActuel = getTour();
		tourLabel.Text = "Mandat N° : " + niveau.ToString() + " / Année : " + tourActuel.ToString();
	}

	private int getTour(){
		if (tour <= 15){
			return tour % 5;
		} 
		else {
			return tour; 
		}
	}

	private int getNiveau(int niv){
		if (tour >= 1 && tour <= 5) return 1;
		if (tour >= 6 && tour <= 10) return 2;
		if (tour >= 11 && tour <= 15) return 3;
		return niv; 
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
						GD.Print("Area3D FOUND for building: " + building.Name + " , Cliquable : " + levelBuildings[batUnlock].Contains(building.Name).ToString());
						area.SetBlockSignals(!levelBuildings[batUnlock].Contains(building.Name));
					}
					else
					{
						GD.Print("Area3D not found for building: " + building.Name);
					}
				}
			}
		}
	}

	public void _on_next_tour_pressed()
    {
        Global global = (Global)GetNode("/root/Global");
        int OLD_NV = niveau;
        if (tour == 5 || tour == 10 || tour == 15){
			batUnlock += 2; 
			if (batUnlock > 5){
				batUnlock = 5;
			}
            global.showInformationEnd();
			global.donEtat();
            GetTree().Paused = true;
        }
		else{
			global.showInformationNiveau();
			GetTree().Paused = true;
		}
        NextLevel();
        global.setNiveau(niveau);
        global.diminueEtatGeneral();
		global.donArgentRegion();
    }
}
