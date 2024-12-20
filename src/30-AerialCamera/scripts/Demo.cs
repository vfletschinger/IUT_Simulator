using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// Script lié à la scène Demo, représentant l'interface principale du jeu.
/// </summary>
public partial class Demo : Node3D
{
	/// <summary>
	/// Label pour afficher le tour actuel.
	/// </summary>
	/// <value>
	/// Instance de Label.
	/// </value>
	private Label tourLabel;

	/// <summary>
	/// Numéro du tour actuel.
	/// </summary>
	/// <value>
	/// Valeur entière positive.
	/// </value>
	private int tour = 0;

	/// <summary>
	/// Niveau actuel.
	/// </summary>
	/// <value>
	/// Valeur entière positive.
	/// </value>
	private int niveau = 0;

	/// <summary>
	/// Niveau actuel du mandat.
	/// </summary>
	/// <value>
	/// Valeur entière positive.
	/// </value>
	private int batUnlock = 1;

	/// <summary>
	/// Dictionnaire des bâtiments disponibles par niveau.
	/// </summary>
	/// <value>
	/// Dictionnaire avec des clés de type int et des valeurs de type List<string>.
	/// </value>
	private Dictionary<int, List<string>> levelBuildings = new Dictionary<int, List<string>>
	{
		{ 1, new List<string> { "INFORMATIQUE" } },
		{ 2, new List<string> { "INFORMATIQUE", "GC" } },
		{ 3, new List<string> { "INFORMATIQUE", "GC", "CENTRAL" } },
		{ 4, new List<string> { "INFORMATIQUE", "GC", "CENTRAL", "TC" } },
		{ 5, new List<string> { "INFORMATIQUE", "GC", "CENTRAL", "TC", "CHIMIE" } },
	};

	/// <summary>
	/// Méthode appelée lorsque le nœud entre dans l'arbre de scène pour la première fois.
	/// </summary>
	public override void _Ready()
	{
		Global global = (Global)GetNode("/root/Global");
        global._audioPlayer = GetNode<AudioStreamPlayer>("Son");
		
		// Récupère le label pour afficher le tour actuel.
		tourLabel = GetNode<Label>("ControlTour/Niveau");

		// Met à jour l'affichage du tour.
		UpdateTour();

		// Met à jour l'interactivité des bâtiments.
		UpdateBuildingInteractivity();
		global.setNiveau(niveau);
	}

	/// <summary>
	/// Méthode appelée à chaque frame. 'delta' est le temps écoulé depuis la frame précédente.
	/// </summary>
	/// <param name="delta">
	/// Temps écoulé depuis la frame précédente.
	/// </param>
	public override void _Process(double delta)
	{
		// met à jour automatiquement les labels LabelReputation, LabelEtat et LabelTaux en fonction des moyennes du général
		//UpdateLabels();
	}


	public void UpdateLabels(){
		// Récupère le nœud global.
		Global global = (Global)GetNode("/root/Global");

		// Récupère les labels pour afficher les informations.
		Label rep = GetNode<Label>("LabelReputation");
		Label etat = GetNode<Label>("LabelGeneral");
		Label taux = GetNode<Label>("LabelReussite");

		// Met à jour les labels.
		rep.Text = global.getMoyenneReputation().ToString() + " %";
		etat.Text = global.getMoyenneEtat().ToString() + " %";
		taux.Text = global.getMoyenneReussite().ToString() + " %";
		GD.Print("UpdateLabels");
		GD.Print(global.getMoyenneReussite().ToString());
	}


	/// <summary>
	/// Méthode pour passer au tour suivant.
	/// </summary>
	public void NextLevel()
	{
		// Incrémente le tour.
		tour++;

		// Met à jour l'affichage du tour.
		UpdateTour();

		// Met à jour l'interactivité des bâtiments.
		UpdateBuildingInteractivity();
	}

	/// <summary>
	/// Met à jour l'affichage du numéro de niveau/tour.
	/// </summary>
	private void UpdateTour()
	{
		niveau = getNiveau(niveau);
		int tourActuel = getTour();
		tourLabel.Text = "Mandat N° : " + niveau.ToString() + " / Année : " + tourActuel.ToString();
	}

	private int getTour(){
		if (tour <= 15){
			return tour % 5 + 1;
		} 
		else {
			return tour; 
		}

	}

	/// <summary>
	/// Obtient le niveau en fonction du tour actuel.
	/// </summary>
	/// <returns>
	/// Le niveau actuel.
	/// </returns>
	private int getNiveau(int niv)
	{
		if (tour >= 0 && tour <= 4) return 1;
		if (tour >= 5 && tour <= 9) return 2;
		if (tour >= 10 && tour <= 14) return 3;
		return niv; 

	}

	/// <summary>
	/// Met à jour l'interactivité des bâtiments en fonction du niveau actuel.
	/// </summary>
	private void UpdateBuildingInteractivity()
	{
		GD.Print("UpdateBuildingInteractivity Level : " + niveau.ToString());

		// Récupère le nœud de la ville.
		var CITY = GetNode<Node3D>("CITY");
		if (CITY != null)
		{
			// Parcourt tous les enfants du nœud de la ville.
			foreach (Node child in CITY.GetChildren())
			{
				if (child is Node3D building)
				{
					// Récupère le nœud Area3D du bâtiment.
					var area = building.GetNode<Area3D>("Area3D");
					if (area != null)
					{
						GD.Print("Area3D FOUND for building: " + building.Name + " , Cliquable : " + levelBuildings[batUnlock].Contains(building.Name).ToString());

						// Met à jour l'interactivité du bâtiment.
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

	/// <summary>
	/// Méthode appelée lorsque le bouton de tour suivant est pressé.
	/// </summary>
	public void _on_next_tour_pressed()
	{
		Global global = (Global)GetNode("/root/Global");
        if (tour == 4 || tour == 9 || tour == 14){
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
