using Godot;
using System;

public partial class CGBIGAREA : Area3D
{

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		 
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}

	private void _on_input_event(Node camera, InputEvent @event, Vector3 eventPosition, Vector3 normal, int shapeIdx)
    {
        if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed)
        {
            if (mouseEvent.ButtonIndex == MouseButton.Left)
            {
            
                Global global = (Global)GetNode("/root/Global");

                // Récupérer un Label par son nom
                var label1 = global.GetLabel("Titre");
            
			
                if (label1 != null)
                {
                    label1.Text = "Bâtiment Génie Civil !";
                }

                var label2 = global.GetLabel("Texte1");
                if (label2 != null)
                {
                    label2.Text = "Réputation des Génies Civils :";
                }
            }
        }
    }

    
}
