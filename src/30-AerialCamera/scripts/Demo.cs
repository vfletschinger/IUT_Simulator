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
	private int tour = 1;

	/// <summary>
	/// Niveau actuel.
	/// </summary>
	/// <value>
	/// Valeur entière positive.
	/// </value>
	private int niveau = 1;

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
		// Récupère le label pour afficher le tour actuel.
		tourLabel = GetNode<Label>("ControlTour/Niveau");

		// Met à jour l'affichage du tour.
		UpdateTour();

		// Met à jour l'interactivité des bâtiments.
		UpdateBuildingInteractivity();

		// Stocke les valeurs initiales.
		StoreInitialValues();
	}

	/// <summary>
	/// Méthode appelée à chaque frame. 'delta' est le temps écoulé depuis la frame précédente.
	/// </summary>
	/// <param name="delta">
	/// Temps écoulé depuis la frame précédente.
	/// </param>
	public override void _Process(double delta)
	{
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

		// Vérifie si la partie est terminée (niveau est égal à 69)
		if (niveau == 69)
		{
			GD.Print("ENDS -> SCREEN DISPLAYED");
			GD.Print("Niveau est bien égal à 69");

			// Charge et instancie l'écran de fin de niveau.
			var lvlendscreen = GD.Load<PackedScene>("res://30-AerialCamera/lvlendscreen.tscn").Instantiate();
			AddChild(lvlendscreen);

			GetTree().Paused = true;
		}
		else
		{
			GD.Print("Niveau n'est pas égal à 69. NIVEAU = " + niveau);
		}
	}

	/// <summary>
	/// Met à jour l'affichage du numéro de niveau/tour.
	/// </summary>
	private void UpdateTour()
	{
		// Met à jour le niveau en fonction du tour.
		niveau = getNiveau();

		// Met à jour le texte du label.
		tourLabel.Text = "LVL : " + niveau.ToString() + " / Tour : " + tour.ToString();
	}

	/// <summary>
	/// Obtient le niveau en fonction du tour actuel.
	/// </summary>
	/// <returns>
	/// Le niveau actuel.
	/// </returns>
	private int getNiveau()
	{
		if (tour >= 1 && tour <= 3) return 1;
		if (tour >= 4 && tour <= 6) return 2;
		if (tour >= 7 && tour <= 9) return 3;
		if (tour >= 10 && tour <= 12) return 4;
		if (tour >= 13 && tour <= 15) return 5;
		return 69;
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
						GD.Print("Area3D FOUND for building: " + building.Name + " , Cliquable : " + levelBuildings[niveau].Contains(building.Name).ToString());

						// Met à jour l'interactivité du bâtiment.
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

	/// <summary>
	/// Méthode appelée lorsque le bouton de tour suivant est pressé.
	/// </summary>
	public void _on_next_tour_pressed()
	{
		// Récupère le nœud global.
		Global global = (Global)GetNode("/root/Global");

		// Stocke le niveau actuel.
		int OLD_NV = niveau;
		GD.Print("OLD_NV : " + OLD_NV);

		// Vérifie si la partie est fini
		if (tour == 15)
		{
			GD.Print("Niveau 16 !");

			// Affiche les informations de fin.
			global.showInformationEnd();

			// Met le jeu en pause.
			GetTree().Paused = true;
		}

		// Passe au tour suivant.
		NextLevel();
		GD.Print("Niveau apres : NextLevel() :" + niveau);

		// Vérifie si on passe au niveau suivant.
		if (OLD_NV == (niveau - 1))
		{
			// Affiche les informations du niveau.
			global.showInformationNiveau();

			// Stocke les valeurs du début du niveau
			StoreInitialValues();

			// Met le jeu en pause.
			GetTree().Paused = true;
		}
		else
		{
			GD.Print("pas de StoreInitialValues()");
		}

		// Met à jour le niveau et diminue l'état général.
		global.setNiveau(niveau);
		global.diminueEtatGeneral();
	}

	/// <summary>
	/// Stocke les valeurs initiales pour le niveau actuel.
	/// </summary>
	private void StoreInitialValues()
	{
		GD.Print("StoreInitialValues for level " + niveau);

		// Récupère le nœud global.
		Global global = (Global)GetNode("/root/Global");

		// Stocke les valeurs initiales.
		global.startLVL_money = global.gain;
		/*		
		! global.startLVL_reputation = global.getMoyennReputation();
		! global.startLVL_taux_reussite = global.getMoyennetaux_reussite();
		! global.startLVL_etat_general = global.getMoyenneetat_general;
		*/

		// Affiche les valeurs initiales qu'on a stocké
		GD.Print("Money : " + global.startLVL_money + "€");
		GD.Print("Reputation : " + global.startLVL_reputation);
		GD.Print("Taux de reussite : " + global.startLVL_taux_reussite);
		GD.Print("Etat General : " + global.startLVL_etat_general);
	}
}
