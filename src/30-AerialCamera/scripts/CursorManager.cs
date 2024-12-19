using Godot;

namespace Tutorial30_AerialCamera
{
	/// <summary>
	/// Classe pour gérer les curseurs personnalisés.
	/// </summary>
	public partial class CursorManager : Node
	{
		/// <summary>
		/// Texture du curseur par défaut.
		/// </summary>
		/// <value>
		/// Instance de Texture2D.
		/// </value>
		Texture2D _defaultCursor;

		/// <summary>
		/// Texture du curseur lorsqu'on clique.
		/// </summary>
		/// <value>
		/// Instance de Texture2D.
		/// </value>
		Texture2D _grabCursor;

		/// <summary>
		/// Méthode appelée lorsque le nœud entre dans l'arbre de scène pour la première fois.
		/// </summary>
		public override void _Ready()
		{
			// Charge les images de curseur personnalisées.
			_defaultCursor = ResourceLoader.Load<Texture2D>("res://30-AerialCamera/art/sprites/hand_point.png");
			_grabCursor = ResourceLoader.Load<Texture2D>("res://30-AerialCamera/art/sprites/hand_closed.png");

			// Définit la forme par défaut du curseur.
			Input.SetCustomMouseCursor(_defaultCursor);
		}

		/// <summary>
		/// Méthode appelée lorsqu'un événement d'entrée est détecté. Ici , le clic de souris.
		/// </summary>
		/// <param name="event">
		/// Événement d'entrée détecté.
		/// </param>
		public override void _Input(InputEvent @event)
		{
			// Vérifie si l'événement est un clic de souris.
			if (@event is InputEventMouseButton e)
			{
				// Change le curseur en fonction de l'état du bouton de la souris.
				if (e.Pressed)
					Input.SetCustomMouseCursor(_grabCursor);
				else
					Input.SetCustomMouseCursor(_defaultCursor);
			}
		}
	}
}
