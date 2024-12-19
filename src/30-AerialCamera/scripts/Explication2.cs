using Godot;
using System;

/// <summary>
/// Script rattaché à la scène de la deuxième page du tutoriel du jeu.
/// </summary>
public partial class Explication2 : Node2D
{
	/// <summary>
	/// Méthode appelée lorsque le nœud entre dans l'arbre de scène pour la première fois.
	/// </summary>
	public override void _Ready()
	{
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
	/// Méthode appelée lorsque le bouton "Skip" est pressé.
	/// </summary>
	private void _on_button_skip_pressed()
	{
		// Récupère le nœud global et cache la deuxième page du tutoriel.
		Global global = (Global)GetNode("/root/Global");
		global.HideExplication2();
	}

	/// <summary>
	/// Méthode appelée lorsque le bouton de passage à la page suivant est pressé.
	/// </summary>
	private void _on_button_next_explication_pressed()
	{
		// Récupère le nœud global, cache la deuxième explication et affiche la troisième explication.
		Global global = (Global)GetNode("/root/Global");
		global.HideExplication2();
		global.showExplication3();
	}

	/// <summary>
	/// Méthode appelée lorsque le bouton de retour à la page précédente est pressé.
	/// </summary>
	private void _on_button_back_explication_pressed()
	{
		// Récupère le nœud global, cache la deuxième explication et affiche la première explication.
		Global global = (Global)GetNode("/root/Global");
		global.HideExplication2();
		global.showExplication1();
	}
}
