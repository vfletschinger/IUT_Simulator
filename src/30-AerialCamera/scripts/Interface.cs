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
	private Label labelRappel;
	public Global global;
	private int tempsRappel = 0; 
	private AudioStreamPlayer jackpot;

	

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		rep = GetNode<Label>("Panel/Rep");
		etat = GetNode<Label>("Panel/Etat");
		taux = GetNode<Label>("Panel/Taux");
		global = (Global)GetNode("/root/Global");
		eleves = GetNode<Label>("Panel/Eleves");
		enseignants = GetNode<Label>("Panel/Enseignants");
		labelRappel = GetNode<Label>("Panel/Rappel");
		jackpot = GetNode<AudioStreamPlayer>("Jackpot");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void _on_button_pressed(){
		labelRappel.Text = "";
		_label1 = GetNode<Label>("Panel/Titre");
		if (_label1.Text  == "Bâtiment Informatique !"){
			if ((float)global.enseignants[0]/(float)global.eleves[0] > 0.05){
				global.enseignants[0] = global.enseignants[0] - 1;
				global.reputation[0] = global.reputation[0] - 3;
				global.gain += 100000;
			}
			else {
				labelRappel.Text = "Personnel insuffisant ! Vous ne pouvez plus en licencier !";
			}
			rep.Text = global.reputation[0].ToString() + " %";
			etat.Text = global.etat_general[0].ToString() + " %";
			taux.Text = global.taux_reussite[0].ToString() + " %";
			eleves.Text = "Nombre d'élèves : " + global.eleves[0].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[0].ToString();
		}

		else if (_label1.Text  == "Bâtiment Techniques de Commercialisation !"){
			if ((float)global.enseignants[3]/(float)global.eleves[3] > 0.05){
				global.enseignants[3] = global.enseignants[3] - 1;
				global.reputation[3] = global.reputation[3] - 3;
				global.gain += 100000;
			}
			else {
				labelRappel.Text = "Personnel insuffisant ! Vous ne pouvez plus en licencier !";
			}
			rep.Text = global.reputation[3].ToString() + " %";
			etat.Text = global.etat_general[3].ToString() + " %";
			taux.Text = global.taux_reussite[3].ToString() + " %";
			eleves.Text = "Nombre d'élèves : " + global.eleves[3].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[3].ToString();
		}

		else if (_label1.Text  == "Bâtiment Information et Communication !"){
			if ((float)global.enseignants[2]/(float)global.eleves[2] > 0.05){
				global.enseignants[2] = global.enseignants[2] - 1;
				global.reputation[2] = global.reputation[2] - 3;
				global.gain += 100000;
			}
			else {
				labelRappel.Text = "Personnel insuffisant ! Vous ne pouvez plus en licencier !"; 
			}
			rep.Text = global.reputation[2].ToString() + " %";
			etat.Text = global.etat_general[2].ToString() + " %";
			taux.Text = global.taux_reussite[2].ToString() + " %";
			eleves.Text = "Nombre d'élèves : " + global.eleves[2].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[2].ToString();
		}

		else if (_label1.Text  == "Bâtiment Génie Civil !"){
			if ((float)global.enseignants[1]/(float)global.eleves[1] > 0.05){
				global.enseignants[1] = global.enseignants[1] - 1;
				global.reputation[1] = global.reputation[1] - 3;
				global.gain += 100000;
			}
			else {
				labelRappel.Text = "Personnel insuffisant ! Vous ne pouvez plus en licencier !";
			}
			rep.Text = global.reputation[1].ToString() + " %";
			etat.Text = global.etat_general[1].ToString() + " %";
			taux.Text = global.taux_reussite[1].ToString() + " %";
			eleves.Text = "Nombre d'élèves : " + global.eleves[1].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[1].ToString();
		}

		else if (_label1.Text  == "Bâtiment Chimie !"){
			if ((float)global.enseignants[4]/(float)global.eleves[4] > 0.05){
				global.enseignants[4] = global.enseignants[4] - 1;
				global.reputation[4] = global.reputation[4] - 3;
				global.gain += 100000;
			}	
			else {
				labelRappel.Text = "Personnel insuffisant ! Vous ne pouvez plus en licencier !";
			}
			rep.Text = global.reputation[4].ToString() + " %";
			etat.Text = global.etat_general[4].ToString() + " %";
			taux.Text = global.taux_reussite[4].ToString() + " %";
			eleves.Text = "Nombre d'élèves : " + global.eleves[4].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[4].ToString();
		}
	}



	private void _on_button_2_pressed(){
		labelRappel.Text = "";
		_label1 = GetNode<Label>("Panel/Titre");
		if (_label1.Text  == "Bâtiment Informatique !"){
			if (global.reputation[0] < 95){
				global.enseignants[0] = global.enseignants[0] + 1;
				global.reputation[0] = global.reputation[0] + 3;
				global.gain -= 100000;
			}	
			else {
				labelRappel.Text = "Votre réputation est assez haute, investissez dans autre chose !";
			}
			rep.Text = global.reputation[0].ToString() + " %";
			etat.Text = global.etat_general[0].ToString() + " %";
			taux.Text = global.taux_reussite[0].ToString() + " %";
			eleves.Text = "Nombre d'élèves : " + global.eleves[0].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[0].ToString();
		}

		else if (_label1.Text  == "Bâtiment Techniques de Commercialisation !"){
			if (global.reputation[0] < 95){
				global.enseignants[3] = global.enseignants[3] + 1;
				global.reputation[3] = global.reputation[3] + 3;
				global.gain -= 100000;
			}
			else {
				labelRappel.Text = "Votre réputation est assez haute, investissez dans autre chose !";
			}
			rep.Text = global.reputation[3].ToString() + " %";
			etat.Text = global.etat_general[3].ToString() + " %";
			taux.Text = global.taux_reussite[3].ToString() + " %";
			eleves.Text = "Nombre d'élèves : " + global.eleves[3].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[3].ToString();
		}

		else if (_label1.Text  == "Bâtiment Information et Communication !"){
			if (global.reputation[0] < 95){
				global.enseignants[2] = global.enseignants[2] + 1;
				global.reputation[2] = global.reputation[2] + 3;
				global.gain -= 100000;
			}
			else {
				labelRappel.Text = "Votre réputation est assez haute, investissez dans autre chose !";
			}
			rep.Text = global.reputation[2].ToString() + " %";
			etat.Text = global.etat_general[2].ToString() + " %";
			taux.Text = global.taux_reussite[2].ToString() + " %";
			eleves.Text = "Nombre d'élèves : " + global.eleves[2].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[2].ToString();
		}

		else if (_label1.Text  == "Bâtiment Génie Civil !"){
			if (global.reputation[0] < 95){
				global.enseignants[1] = global.enseignants[1] + 1;
				global.reputation[1] = global.reputation[1] + 3;
				global.gain -= 100000;
			}
			else {
				labelRappel.Text = "Votre réputation est assez haute, investissez dans autre chose !";
			}
			rep.Text = global.reputation[1].ToString() + " %";
			etat.Text = global.etat_general[1].ToString() + " %";
			taux.Text = global.taux_reussite[1].ToString() + " %";
			eleves.Text = "Nombre d'élèves : " + global.eleves[1].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[1].ToString();
		}

		else if (_label1.Text  == "Bâtiment Chimie !"){
			if (global.reputation[0] < 95){
				global.enseignants[4] = global.enseignants[4] + 1;
				global.reputation[4] = global.reputation[4] + 3;
				global.gain -= 100000;
			}
			else {
				labelRappel.Text = "Votre réputation est assez haute, investissez dans autre chose !"; 
			}
			rep.Text = global.reputation[4].ToString() + " %";
			etat.Text = global.etat_general[4].ToString() + " %";
			taux.Text = global.taux_reussite[4].ToString() + " %";
			eleves.Text = "Nombre d'élèves : " + global.eleves[4].ToString();
			enseignants.Text = "Nombre d'enseignants : " + global.enseignants[4].ToString();
		}
	}



	private void _on_button_3_pressed(){
		labelRappel.Text = "";
		_label1 = GetNode<Label>("Panel/Titre");
		if (_label1.Text  == "Bâtiment Informatique !"){
			if (global.reputation[0] < 95){
				jackpot.Play();
				global.reputation[0] = global.reputation[0] + 5;
				global.targetMoney -= 50000;
			}
			else {
				labelRappel.Text = "Votre réputation est assez haute, investissez dans autre chose !";
			}
			rep.Text = global.reputation[0].ToString() + " %";
			etat.Text = global.etat_general[0].ToString() + " %";
			taux.Text = global.taux_reussite[0].ToString() + " %";
		}
		else if (_label1.Text  == "Bâtiment Techniques de Commercialisation !"){
			if (global.reputation[3] < 95){
				jackpot.Play();
				global.reputation[3] = global.reputation[0] + 5;
				global.targetMoney -= 50000;
			}
			else {
				labelRappel.Text = "Votre réputation est assez haute, investissez dans autre chose !";
			}
			rep.Text = global.reputation[3].ToString() + " %";
			etat.Text = global.etat_general[3].ToString() + " %";
			taux.Text = global.taux_reussite[3].ToString() + " %";
		}
		else if (_label1.Text  == "Bâtiment Information et Communication !"){
			if (global.reputation[2] < 95){
				jackpot.Play();
				global.reputation[2] = global.reputation[0] + 5;
				global.targetMoney -= 50000;
			}
			else {
				labelRappel.Text = "Votre réputation est assez haute, investissez dans autre chose !";
			}
			rep.Text = global.reputation[2].ToString() + " %";
			etat.Text = global.etat_general[2].ToString() + " %";
			taux.Text = global.taux_reussite[2].ToString() + " %";
		}
		else if (_label1.Text  == "Bâtiment Génie Civil !"){
			if (global.reputation[1] < 95){
				jackpot.Play();
				global.reputation[1] = global.reputation[0] + 5;
				global.targetMoney -= 50000;
			}
			else {
				labelRappel.Text = "Votre réputation est assez haute, investissez dans autre chose !";
			}
			rep.Text = global.reputation[1].ToString() + " %";
			etat.Text = global.etat_general[1].ToString() + " %";
			taux.Text = global.taux_reussite[1].ToString() + " %";
		}
		else if (_label1.Text  == "Bâtiment Chimie !"){
			if (global.reputation[4] < 95){
				jackpot.Play();
				global.reputation[4] = global.reputation[0] + 5;
				global.targetMoney -= 50000;
			}
			else {
				labelRappel.Text = "Votre réputation est assez haute, investissez dans autre chose !";
			}
			rep.Text = global.reputation[4].ToString() + " %";
			etat.Text = global.etat_general[4].ToString() + " %";
			taux.Text = global.taux_reussite[4].ToString() + " %";
		}
	}

	private void _on_button_4_pressed(){
		labelRappel.Text = "";
		_label1 = GetNode<Label>("Panel/Titre");
		if (_label1.Text  == "Bâtiment Informatique !"){
			if (global.etat_general[0] <= 60){
				jackpot.Play();
				global.etat_general[0] = global.etat_general[0] + 40;
				global.reputation[0] = global.reputation[0] + 10;
				global.targetMoney -= 5000000;
			}
			else{
				labelRappel.Text = "Votre bâtiment est en assez bon état !";
			}
			rep.Text = global.reputation[0].ToString() + " %";
			etat.Text = global.etat_general[0].ToString() + " %";
			taux.Text = global.taux_reussite[0].ToString() + " %";
		}
		else if (_label1.Text  == "Bâtiment Techniques de Commercialisation !"){
			if (global.etat_general[3] <= 60){
				jackpot.Play();
				global.etat_general[3] = global.etat_general[3] + 40;
				global.reputation[3] = global.reputation[3] + 10;
				global.targetMoney -= 3000000;
			}
			else{
				labelRappel.Text = "Votre bâtiment est en assez bon état !";
			}
			rep.Text = global.reputation[3].ToString() + " %";
			etat.Text = global.etat_general[3].ToString() + " %";
			taux.Text = global.taux_reussite[3].ToString() + " %";
		}
		else if (_label1.Text  == "Bâtiment Information et Communication !"){
			if (global.etat_general[2] <= 60){
				jackpot.Play();
				global.etat_general[2] = global.etat_general[2] + 40;
				global.reputation[2] = global.reputation[2] + 10;
				global.targetMoney -= 8000000;
			}
			else{
				labelRappel.Text = "Votre bâtiment est en assez bon état !";
			}
			rep.Text = global.reputation[2].ToString() + " %";
			etat.Text = global.etat_general[2].ToString() + " %";
			taux.Text = global.taux_reussite[2].ToString() + " %";
		}
		else if (_label1.Text  == "Bâtiment Génie Civil !"){
			if (global.etat_general[1] <= 60){
				jackpot.Play();
				global.etat_general[1] = global.etat_general[1] + 40;
				global.reputation[1] = global.reputation[1] + 10;
				global.targetMoney -= 6000000;
			}
			else{
				labelRappel.Text = "Votre bâtiment est en assez bon état !";
			}
			rep.Text = global.reputation[1].ToString() + " %";
			etat.Text = global.etat_general[1].ToString() + " %";
			taux.Text = global.taux_reussite[1].ToString() + " %";
		}
		else if (_label1.Text  == "Bâtiment Chimie !"){
			if (global.etat_general[4] <= 60){
				jackpot.Play();
				global.etat_general[4] = global.etat_general[4] + 40;
				global.reputation[4] = global.reputation[4] + 10;
				global.targetMoney -= 5000000;
			}
			else{
				labelRappel.Text = "Votre bâtiment est en assez bon état !";
			}
			rep.Text = global.reputation[4].ToString() + " %";
			etat.Text = global.etat_general[4].ToString() + " %";
			taux.Text = global.taux_reussite[4].ToString() + " %";
		}
	}
}