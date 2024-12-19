using Godot;
using System;

/// <summary>
/// Classe représentant les informations de niveau dans le jeu.
/// </summary>
public partial class InformationNiveau : Node2D
{
	/// <summary>
	/// Label pour afficher le titre des informations de niveau.
	/// </summary>
	/// <value>
	/// Instance de Label.
	/// </value>
	private Label titre;

	/// <summary>
	/// Niveau actuel.
	/// </summary>
	/// <value>
	/// Valeur entière positive.
	/// </value>
	private int niveau;

	/// <summary>
	/// Méthode appelée lorsque le nœud entre dans l'arbre de scène pour la première fois.
	/// </summary>
	public override void _Ready()
	{
		// Récupère le label pour afficher le titre des informations de niveau.
		titre = GetNode<Label>("Control/TitreInfoNiveau");

		// Récupère le nœud global.
		Global global = (Global)GetNode("/root/Global");

		// Récupère le niveau actuel.
		niveau = global.getNiveau();

		// Met à jour le texte du titre.
		titre.Text = "Recap du niveau " + niveau + ": ";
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
	/// Méthode appelée lorsque le bouton "Skip Info Niveau" est pressé.
	/// </summary>
	public void _on_buttuon_skip_info_niveau_pressed()
	{
		// Récupère le nœud global et cache les informations de niveau.
		Global global = (Global)GetNode("/root/Global");
		global.HideInformationNiveau();
	}
}
