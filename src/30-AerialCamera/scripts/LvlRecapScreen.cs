using Godot;
using System;

public partial class LvlRecapScreen : CanvasLayer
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
	
	public void _on_button_restart_pressed()
	{
		GetTree().Paused = false;
		Global global = (Global)GetNode("/root/Global");
		global.HideInformationNiveau();
		GetTree().ChangeSceneToFile("res://30-AerialCamera/sceneDentree.tscn");
	}
	
	public void _on_button_next_pressed()
	{
		Global global = (Global)GetNode("/root/Global");
		GetTree().Paused = false;
		global.HideInformationNiveau();
	}

	private void UpdateLabels(){
		var global = (Global)GetNode("/root/Global");
		if (global != null)
		{
			var labelMoney = GetNode<Label>("Panel_Main/Label_Argent");
			var labelReputation = GetNode<Label>("Panel_Main/Label_Reputation");
			var labelEtatGeneral = GetNode<Label>("Panel_Main/Label_EtatGeneral");
			var labelTauxReussite = GetNode<Label>("Panel_Main/Label_TauxDeReussite");

			if (labelMoney != null)
			{
				labelMoney.Text = "Argent : " + global.targetMoney.ToString() + " € ";
			}

			if (labelReputation != null)
			{
				labelReputation.Text = "Réputation : " + global.getMoyenneReputation();
			}

			if (labelEtatGeneral != null)
			{
				labelEtatGeneral.Text = "État général : " + global.getMoyenneEtat();
			}

			if (labelTauxReussite != null)
			{
				labelTauxReussite.Text = "Taux de réussite : " + global.getMoyenneReussite();
			}
		}
		else
		{
			GD.PrintErr("Erreur : Impossible de trouver le singleton Global.");
		}
	}

}
