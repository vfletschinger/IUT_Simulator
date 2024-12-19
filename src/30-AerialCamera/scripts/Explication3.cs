using Godot;
using System;

/// <summary>
/// Script rattaché à la scène de la troisième page du tutoriel du jeu.
/// </summary>
public partial class Explication3 : Node2D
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
	/// Méthode appelée lorsque le bouton "Start" pour quitter le tutoriel est pressé
	/// </summary>
	private void _on_button_skip_pressed()
	{
		// Récupère le nœud global et cache la troisième explication.
		Global global = (Global)GetNode("/root/Global");
		global.HideExplication3();
	}

	/// <summary>
	/// Méthode appelée lorsque le bouton de prochaine page est pressé.
	/// </summary>
	private void _on_button_next_explication_pressed()
	{
		// Récupère le nœud global, cache la troisième explication et affiche la deuxième explication.
		Global global = (Global)GetNode("/root/Global");
		global.HideExplication3();
		global.showExplication2();
	}
}
