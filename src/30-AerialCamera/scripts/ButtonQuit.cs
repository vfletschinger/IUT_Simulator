using Godot;
using System;

/// <summary>
/// Classe représentant un bouton de quitter dans le jeu.
/// </summary>
public partial class ButtonQuit : Button
{
	/// <summary>
	/// Méthode appelée lorsque le nœud entre dans l'arbre de scène pour la première fois.
	/// </summary>
	public override void _Ready()
	{
		/// Récupère le nœud du bouton "ButtonQuit" dans le conteneur "VBoxContainer".
		var button = GetNode<Button>("VBoxContainer/ButtonQuit");

		/// Ajoute un gestionnaire d'événement pour l'événement "Pressed" du bouton.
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
	/// Méthode appelée lorsque le bouton est pressé.
	/// </summary>
	private void _on_pressed()
	{
		/// Quitte l'application.
		GetTree().Quit();
	}
}
