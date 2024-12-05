using Godot;
using System;

public partial class Demo : Node3D
{
	
	public PackedScene progressBar = ResourceLoader.Load<PackedScene>("res://30-AerialCamera/barre_2_progression.tscn");
	
	private Control PBinstance;
	public override void _Ready()
	{
		if (progressBar!=null){
			PBinstance = progressBar.Instantiate<Control>();
			AddChild(PBinstance);
			PBinstance.Visible = true;
			
		}
		else{
			GD.PrintErr("Impossible de charger la scène progressBar!");
		}
		
		 
	}
	
	

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
}
