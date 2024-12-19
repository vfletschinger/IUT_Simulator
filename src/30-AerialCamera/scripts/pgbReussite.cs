using Godot;
using System;

public partial class pgbReussite : TextureProgressBar
{
	private Global global;
	private int niveau;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		global  = (Global)GetNode("/root/Global");
		niveau = global.getNiveau();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(global.getNiveau() != niveau){
			niveau = global.getNiveau();
			this.Value = global.getMoyenneReussite();
		}
		updateColor();
	}

	public void updateColor(){
		if(this.Value <= 50){
			this.SetProgressTexture((Texture2D)GD.Load("res://30-AerialCamera/art/models/most rounded/progress bar most rounded progress red.png"));
		}
		else if(this.Value <= 75){
			this.SetProgressTexture((Texture2D)GD.Load("res://30-AerialCamera/art/models/most rounded/progress bar most rounded progress blue.png"));
		}
		else{
			this.SetProgressTexture((Texture2D)GD.Load("res://30-AerialCamera/art/models/most rounded/progress bar most rounded progress green.png"));		
		}
	}
}