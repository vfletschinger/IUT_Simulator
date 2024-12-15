using Godot;
using System;

public partial class Interface : Control
{
	private Label _label1;
	private Label rep;
	private Label etat;
	private Label taux;
	private Label eleves;
	private Label enseignants;

	public Global global;
	

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		rep = GetNode<Label>("Panel/Rep");
		etat = GetNode<Label>("Panel/Etat");
		taux = GetNode<Label>("Panel/Taux");
		global = (Global)GetNode("/root/Global");
		eleves = GetNode<Label>("Panel/Eleves");
		enseignants = GetNode<Label>("Panel/Enseignants");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void _on_button_pressed(){
		_label1 = GetNode<Label>("Panel/Titre");
		if (_label1.Text  == "Bâtiment Informatique !"){
			global.enseignants[0] = global.enseignants[0] - 5;
			global.reputation[0] = global.reputation[0] - 15;
			global.gain += 2000;
			rep.Text = global.reputation[0].ToString();
			etat.Text = global.etat_general[0].ToString();
			taux.Text = global.taux_reussite[0].ToString();
			eleves.Text = "Nombre d'élèves : " + global.eleves[0].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[0].ToString();
		}
		else if (_label1.Text  == "Bâtiment Techniques de Commercialisation !"){
			global.enseignants[3] = global.enseignants[3] - 5;
			global.reputation[3] = global.reputation[3] - 15;
			global.gain += 2000;
			rep.Text = global.reputation[3].ToString();
			etat.Text = global.etat_general[3].ToString();
			taux.Text = global.taux_reussite[3].ToString();
			eleves.Text = "Nombre d'élèves : " + global.eleves[3].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[3].ToString();
		}
		else if (_label1.Text  == "Bâtiment Information et Communication !"){
			global.enseignants[2] = global.enseignants[2] - 5;
			global.reputation[2] = global.reputation[2] - 15;
			global.gain += 2000;
			rep.Text = global.reputation[2].ToString();
			etat.Text = global.etat_general[2].ToString();
			taux.Text = global.taux_reussite[2].ToString();
			eleves.Text = "Nombre d'élèves : " + global.eleves[2].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[2].ToString();
		}
		else if (_label1.Text  == "Bâtiment Génie Civil !"){
			global.enseignants[1] = global.enseignants[1] - 5;
			global.reputation[1] = global.reputation[1] - 15;
			global.gain += 2000;
			rep.Text = global.reputation[1].ToString();
			etat.Text = global.etat_general[1].ToString();
			taux.Text = global.taux_reussite[1].ToString();
			eleves.Text = "Nombre d'élèves : " + global.eleves[1].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[1].ToString();
		}
		else if (_label1.Text  == "Bâtiment Chimie !"){
			global.enseignants[4] = global.enseignants[4] - 5;
			global.reputation[4] = global.reputation[4] - 15;
			global.gain += 2000;
			rep.Text = global.reputation[4].ToString();
			etat.Text = global.etat_general[4].ToString();
			taux.Text = global.taux_reussite[4].ToString();
			eleves.Text = "Nombre d'élèves : " + global.eleves[4].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[4].ToString();
		}
	}
	private void _on_button_2_pressed(){
		_label1 = GetNode<Label>("Panel/Titre");
		if (_label1.Text  == "Bâtiment Informatique !"){
			global.enseignants[0] = global.enseignants[0] + 5;
			global.reputation[0] = global.reputation[0] + 15;
			global.gain -= 2000;
			rep.Text = global.reputation[0].ToString();
			etat.Text = global.etat_general[0].ToString();
			taux.Text = global.taux_reussite[0].ToString();
			eleves.Text = "Nombre d'élèves : " + global.eleves[0].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[0].ToString();
		}
		else if (_label1.Text  == "Bâtiment Techniques de Commercialisation !"){
			global.enseignants[3] = global.enseignants[3] + 5;
			global.reputation[3] = global.reputation[3] + 15;
			global.gain -= 2000;
			rep.Text = global.reputation[3].ToString();
			etat.Text = global.etat_general[3].ToString();
			taux.Text = global.taux_reussite[3].ToString();
			eleves.Text = "Nombre d'élèves : " + global.eleves[3].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[3].ToString();
		}
		else if (_label1.Text  == "Bâtiment Information et Communication !"){
			global.enseignants[2] = global.enseignants[2] + 5;
			global.reputation[2] = global.reputation[2] + 15;
			global.gain -= 2000;
			rep.Text = global.reputation[2].ToString();
			etat.Text = global.etat_general[2].ToString();
			taux.Text = global.taux_reussite[2].ToString();
			eleves.Text = "Nombre d'élèves : " + global.eleves[2].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[2].ToString();
		}
		else if (_label1.Text  == "Bâtiment Génie Civil !"){
			global.enseignants[1] = global.enseignants[1] + 5;
			global.reputation[1] = global.reputation[1] + 15;
			global.gain -= 2000;
			rep.Text = global.reputation[1].ToString();
			etat.Text = global.etat_general[1].ToString();
			taux.Text = global.taux_reussite[1].ToString();
			eleves.Text = "Nombre d'élèves : " + global.eleves[1].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[1].ToString();
		}
		else if (_label1.Text  == "Bâtiment Chimie !"){
			global.enseignants[4] = global.enseignants[4] + 5;
			global.reputation[4] = global.reputation[4] + 15;
			global.gain -= 2000;
			rep.Text = global.reputation[4].ToString();
			etat.Text = global.etat_general[4].ToString();
			taux.Text = global.taux_reussite[4].ToString();
			eleves.Text = "Nombre d'élèves : " + global.eleves[4].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[4].ToString();
		}
	}

	private void _on_button_3_pressed(){
		_label1 = GetNode<Label>("Panel/Titre");
		if (_label1.Text  == "Bâtiment Informatique !"){
			global.reputation[0] = global.reputation[0] + 40;
			global.gain -= 1500;
			rep.Text = global.reputation[0].ToString();
			etat.Text = global.etat_general[0].ToString();
			taux.Text = global.taux_reussite[0].ToString();
		}
		else if (_label1.Text  == "Bâtiment Techniques de Commercialisation !"){
			global.reputation[3] = global.reputation[3] + 40;
			global.gain -= 1500;
			rep.Text = global.reputation[3].ToString();
			etat.Text = global.etat_general[3].ToString();
			taux.Text = global.taux_reussite[3].ToString();
		}
		else if (_label1.Text  == "Bâtiment Information et Communication !"){
			global.reputation[2] = global.reputation[2] + 40;
			global.gain -= 1500;
			rep.Text = global.reputation[2].ToString();
			etat.Text = global.etat_general[2].ToString();
			taux.Text = global.taux_reussite[2].ToString();
		}
		else if (_label1.Text  == "Bâtiment Génie Civil !"){
			global.reputation[1] = global.reputation[1] + 40;
			global.gain -= 1500;
			rep.Text = global.reputation[1].ToString();
			etat.Text = global.etat_general[1].ToString();
			taux.Text = global.taux_reussite[1].ToString();
		}
		else if (_label1.Text  == "Bâtiment Chimie !"){
			global.reputation[4] = global.reputation[4] + 40;
			global.gain -= 1500;
			rep.Text = global.reputation[4].ToString();
			etat.Text = global.etat_general[4].ToString();
			taux.Text = global.taux_reussite[4].ToString();
		}
	}

	private void _on_button_4_pressed(){
		_label1 = GetNode<Label>("Panel/Titre");
		if (_label1.Text  == "Bâtiment Informatique !"){
			global.etat_general[0] = global.etat_general[0] + 40;
			global.reputation[0] = global.reputation[0] + 10;
			global.gain -= 3000;
			rep.Text = global.reputation[0].ToString();
			etat.Text = global.etat_general[0].ToString();
			taux.Text = global.taux_reussite[0].ToString();
		}
		else if (_label1.Text  == "Bâtiment Techniques de Commercialisation !"){
			global.etat_general[3] = global.etat_general[3] + 40;
			global.reputation[3] = global.reputation[3] + 10;
			global.gain -= 3000;
			rep.Text = global.reputation[3].ToString();
			etat.Text = global.etat_general[3].ToString();
			taux.Text = global.taux_reussite[3].ToString();
		}
		else if (_label1.Text  == "Bâtiment Information et Communication !"){
			global.etat_general[2] = global.etat_general[2] + 40;
			global.reputation[2] = global.reputation[2] + 10;
			global.gain -= 3000;
			rep.Text = global.reputation[2].ToString();
			etat.Text = global.etat_general[2].ToString();
			taux.Text = global.taux_reussite[2].ToString();
		}
		else if (_label1.Text  == "Bâtiment Génie Civil !"){
			global.etat_general[1] = global.etat_general[1] + 40;
			global.reputation[1] = global.reputation[1] + 10;
			global.gain -= 3000;
			rep.Text = global.reputation[1].ToString();
			etat.Text = global.etat_general[1].ToString();
			taux.Text = global.taux_reussite[1].ToString();
		}
		else if (_label1.Text  == "Bâtiment Chimie !"){
			global.etat_general[4] = global.etat_general[4] + 40;
			global.reputation[4] = global.reputation[4] + 10;
			global.gain -= 3000;
			rep.Text = global.reputation[4].ToString();
			etat.Text = global.etat_general[4].ToString();
			taux.Text = global.taux_reussite[4].ToString();
		}
	}
}