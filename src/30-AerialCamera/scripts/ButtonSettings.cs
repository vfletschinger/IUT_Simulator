using Godot;
using System;

/// <summary>
/// Script associé ButtonSettings qui représente un bouton de paramètres dans le jeu.
/// </summary>
public partial class ButtonSettings : Button
{
	/// <summary>
	/// Méthode appelée lorsque le nœud entre dans l'arbre de scène pour la première fois.
	/// </summary>
	public override void _Ready()
	{
		// Récupère le nœud du bouton "ButtonSettings".
		var button = GetNode<Button>("ButtonSettings");

		// Ajoute un gestionnaire d'événement pour l'événement "Pressed" du bouton.
		button.Pressed += _on_pressed;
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
	/// Méthode appelée lorsque le bouton de paramètres est pressé.
	/// </summary>
	private void _on_pressed()
	{
		// Récupère le nœud global et affiche les paramètres.
		Global global = (Global)GetNode("/root/Global");
		global.ShowParam();
	}
}
