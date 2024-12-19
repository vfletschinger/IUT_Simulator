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
	///<summary>
	/// met à jour l'état de la jauge quand le niveau change (appelée à chaque frame, ne fait rien si le niveau reste le même)
	///</summary>
	public override void _Process(double delta)
	{
		if(global.getNiveau() != niveau){
			niveau = global.getNiveau();
			this.Value = global.getMoyenneEtat();
		}
		updateColor();
	}

	///<summary>
	///change dynamiquement la texture de la jauge pour qu'elle change de couleur en fonction de sa Value
	///</summary>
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