using Godot;
using System;
using System.Collections.Generic;


public partial class Demo : Node3D
{
	// Variables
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
		tourLabel = GetNode<Label>("ControlTour/Niveau");
		UpdateTour();
		UpdateBuildingInteractivity();
        StoreInitialValues();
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

		if (niveau == 69)
        {
            GD.Print("ENDS -> SCREEN DISPLAYED");
            GD.Print("Niveau est bien égal à 69");
            var lvlendscreen = GD.Load<PackedScene>("res://30-AerialCamera/lvlendscreen.tscn").Instantiate();
            AddChild(lvlendscreen);
            GetTree().Paused = true;
        }
        else
        {
            GD.Print("Niveau n'est pas égal à 69. NIVEAU = " + niveau);
        }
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
						GD.Print("Area3D FOUND for building: " + building.Name + " , Cliquable : " + levelBuildings[niveau].Contains(building.Name).ToString());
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
        Global global = (Global)GetNode("/root/Global");
        int OLD_NV = niveau; 
        GD.Print("OLD_NV : " + OLD_NV);
        if (tour == 15){
            GD.Print("Niveau 16 !");
            global.showInformationEnd();
            GetTree().Paused = true;
        }
        NextLevel();
        GD.Print("Niveau apres : NextLevel() :" + niveau);
        if (OLD_NV == (niveau - 1)) {
            global.showInformationNiveau();
            StoreInitialValues(); 
            GetTree().Paused = true;

        }
        else {
            GD.Print("pas de StoreInitialValues()");
        }

        global.setNiveau(niveau);
        global.diminueEtatGeneral();
    }

	private void StoreInitialValues()
    {
        GD.Print("StoreInitialValues for level " + niveau);
        Global global = (Global)GetNode("/root/Global");
        global.startLVL_money = global.gain;
        /*
        global.startLVL_reputation = global.getMoyennReputation();
        global.startLVL_taux_reussite = global.getMoyennetaux_reussite();
        global.startLVL_etat_general = global.getMoyenneetat_general;
        */
        GD.Print("Money : " + global.startLVL_money + "€");
        GD.Print("Reputation : " + global.startLVL_reputation);
        GD.Print("Taux de reussite : " + global.startLVL_taux_reussite);
        GD.Print("Etat General : " + global.startLVL_etat_general);
    }
}
