using Godot;
using System;

public partial class Demo : Node3D
{
	public PackedScene UiScene = ResourceLoader.Load<PackedScene>("res://30-AerialCamera/interface.tscn");

	private Control _uiInstance; // Correction : Utilisation de Control au lieu de CanvasLayer


	public override void _Ready()
	{
		// Vérifie que la scène d'interface existe
		if (UiScene != null)
		{
			// Instancier la scène
			_uiInstance = UiScene.Instantiate<Control>();

			// Ajouter l'interface comme enfant de la scène actuelle
			AddChild(_uiInstance);

			// Positionnement pour s'assurer qu'elle est visible au premier plan
			_uiInstance.Visible = true;

			// Ajoute les Labels au singleton
			Global global = (Global)GetNode("/root/Global");
			var label1 = _uiInstance.GetNode<Label>("CanvasLayer/Panel/Titre");
			var label2 = _uiInstance.GetNode<Label>("CanvasLayer/Panel/Texte1");

			global.AddLabel("Titre", label1);
			global.AddLabel("Texte1", label2);
		}
		else
		{
			GD.PrintErr("Impossible de charger la scène d'interface !");
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	// Exemple de fonction pour afficher ou masquer l'interface
	public void ToggleUI(bool isVisible)
	{
		if (_uiInstance != null)
		{
			_uiInstance.Visible = isVisible;
		}
	}
	
}
