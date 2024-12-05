using Godot;
using System;

public partial class ProgressBarScript : ProgressBar
{
	private ProgressBar _pgb;
	private Button mybutton;
	private float _progress;

	public override void _Ready()
	{
		_pgb = GetNode<ProgressBar>("ProgressBar");
		// Initialisation si nécessaire
		update(_pgb, 0);
	}

	public void _Process(float delta)
	{
		update(_pgb, 25);
	}
	
	public void update(ProgressBar pgb, float value){
		// Mettre à jour la progression ici
		_progress += value * 0.1f; // Exemple de mise à jour de la progression
		if (_progress>=1.0){
			pgb.Value = 1;
			_progress = 1;
		}
		else{
			pgb.Value = _progress;
		} // Mettre à jour la valeur de la barre de progression
	}
	

}
