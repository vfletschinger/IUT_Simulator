using Godot;
using System;

public partial class Lvlendscreen : CanvasLayer
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		UpdateLabels();
	} 

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	///<summary>
	/// Change la scène en cours (scène de fin de partie) pour revenir à la scène de départ, puis ferme la scène en cours
	///</summary>

	public void _on_button_restart_pressed()
	{
		GetTree().Paused = false;
		Global global = (Global)GetNode("/root/Global");
		GetTree().ChangeSceneToFile("res://30-AerialCamera/sceneDentree.tscn");
		global.HideInformationEnd();
	}

	///<summary> 
	/// récupère les noeuds en charge de l'affichage des statistiques de jeu et les réinitialise à la valeur de départ
	///</summary>

	private void UpdateLabels()
	{
		var global = (Global)GetNode("/root/Global");
		if (global != null)
		{
			var labelMoney = GetNode<Label>("Panel_Main/Label_Argent");
			var labelReputation = GetNode<Label>("Panel_Main/Label_Reputation");
			var labelEtatGeneral = GetNode<Label>("Panel_Main/Label_EtatGeneral");
			var labelTauxReussite = GetNode<Label>("Panel_Main/Label_TauxDeReussite");

			if (labelMoney != null)
			{
				labelMoney.Text += global.startLVL_money.ToString() + " € ";
			}

			if (labelReputation != null)
			{
				labelReputation.Text += global.startLVL_reputation.ToString();
			}

			if (labelEtatGeneral != null)
			{
				labelEtatGeneral.Text += global.startLVL_etat_general.ToString();
			}

			if (labelTauxReussite != null)
			{
				labelTauxReussite.Text += global.startLVL_taux_reussite.ToString();
			}
		}
	}
	
	
}
