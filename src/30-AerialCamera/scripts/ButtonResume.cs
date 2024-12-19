using Godot;
using System;

/// <summary>
/// Script associé au ButtonResume qui représente un bouton de reprise dans le jeu.
/// </summary>
public partial class ButtonResume : Node2D
{
	/// <summary>
	/// Méthode appelée lorsque le nœud entre dans l'arbre de scène pour la première fois.
	/// </summary>
	public override void _Ready()
	{
		/// Récupère le nœud du bouton "ButtonResume" dans le conteneur "VBoxContainer".
		var buttonStart = GetNode<Button>("VBoxContainer/ButtonResume");

		/// Ajoute un gestionnaire d'événement pour l'événement "Pressed" du bouton.
		buttonStart.Pressed += _on_button_start_pressed;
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
	/// Méthode appelée lorsque le bouton de reprise est pressé.
	/// </summary>
	private void _on_button_start_pressed()
	{

		/// Récupère le nœud global et cache le menu.

		Global global = (Global)GetNode("/root/Global");
		global.HideMenu();
	}

	/// <summary>
	/// Méthode appelée lorsque le bouton d'explication est pressé.
	/// </summary>
	private void _on_bouton_start_explication_pressed()
	{
		/// Récupère le nœud global et affiche la page 1 du tutorial avec la fonction showExplication1() de Global.
		Global global = (Global)GetNode("/root/Global");
		global.showExplication1();
	}

	/// <summary>
	/// Méthode appelée lorsque le bouton de licence est pressé.
	/// </summary>
	private void _on_button_licence_pressed()
	{
		/// Récupère le nœud global et affiche la licence avec la fonction showLicence() de Global.
		Global global = (Global)GetNode("/root/Global");
		global.showLicence();
	}
}
