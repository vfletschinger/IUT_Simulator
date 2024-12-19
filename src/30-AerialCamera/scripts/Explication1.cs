using Godot;
using System;

/// <summary>
/// Script rattaché à la scène de la première page du tutoriel du jeu.
/// </summary>
public partial class Explication1 : Node2D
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
		// Récupère le nœud global et cache la page.
		Global global = (Global)GetNode("/root/Global");
		global.HideExplication1();
	}

	/// <summary>
	/// Méthode appelée lorsque le bouton "Next Explication" est pressé pour passéà la seconde page du tutorel.
	/// </summary>
	private void _on_button_next_explication_pressed()
	{
		// Récupère le nœud global, cache la première explication et affiche la deuxième explication.
		Global global = (Global)GetNode("/root/Global");
		global.HideExplication1();
		global.showExplication2();
	}
}
