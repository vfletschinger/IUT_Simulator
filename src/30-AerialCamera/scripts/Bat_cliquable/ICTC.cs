using Godot;
using System;

public partial class ICTC : Area3D
{

	/// <summary>
	/// Les différents _labelX représentent le nom du batiment, ainsi que trois titres : réputation, état général et taux de réussite
	/// </summary>
	private Label _label1;
	private Label _label2;
	private Label _label3;
	private Label _label4;
	/// <summary>
	/// Les différents rep, etat, taux représentent respectivement la réputation l'état général ainsi que le taux de réussite
	/// </summary>
	/// <value>
	/// Les valeurs de ces labels sont comprises entre 0 et 100 pour simuler un pourcentage. 
	/// </value>
	private Label rep;
	private Label etat;
	private Label taux;


	/// <summary>
	/// Les labels eleves et enseignants représentes les élèves et les enseignants du batiment actuel. 
	/// </summary>
	/// <value>
	/// Les élèves ne peuvent pas être négatif et les enseignants ne peuvent pas être inférieur à 1 pour 20 élèves. 
	/// </value>
	private Label eleves;
	private Label enseignants;

	/// <summary>
	///  Instance globale du jeu permettant de partager des données et des paramètres entre les scènes.
	/// </summary>
	public Global global;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_label1 = GetNode<Label>("../../../Interface/Panel/Titre");
        _label2 = GetNode<Label>("../../../Interface/Panel/Texte1");
        _label3 = GetNode<Label>("../../../Interface/Panel/Texte2");
        _label4 = GetNode<Label>("../../../Interface/Panel/Texte3");
        rep = GetNode<Label>("../../../Interface/Panel/Rep");
		etat = GetNode<Label>("../../../Interface/Panel/Etat");
		taux = GetNode<Label>("../../../Interface/Panel/Taux");
        eleves = GetNode<Label>("../../../Interface/Panel/Eleves");
        enseignants = GetNode<Label>("../../../Interface/Panel/Enseignants");
        global = (Global)GetNode("/root/Global");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	/// <summary>
	/// Gère les événements d'entrée (clics de souris) détectés sur un batiment
	/// </summary>
	/// <param name="camera">
	/// Le nœud de la caméra associé à l'événement
	/// </param>
	/// <param name="event">
	/// L'événement d'entrée détecté, ici clic de souris
	/// </param>
	private void _on_input_event(Node camera, InputEvent @event, Vector3 eventPosition, Vector3 normal, int shapeIdx)
	{
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed)
		{
			if (mouseEvent.ButtonIndex == MouseButton.Left)
			{
			   
				_label1.Text = "Bâtiment Information et Communication !";
				_label2.Text = "1) Réputation des ICTC :";
				_label3.Text = "2) État général du bâtiment ICTC :";
				_label4.Text = "3) Taux de réussite des ICTC :";
				rep.Text = global.reputation[2].ToString() + " %";
				etat.Text = global.etat_general[2].ToString() + " %";
				taux.Text = global.taux_reussite[2].ToString() + " %";
				eleves.Text = "Nombre d'élèves : " + global.eleves[2].ToString();
				enseignants.Text = "Nombre d'enseignants : " + global.enseignants[2].ToString();
				Button btn = GetNode<Button>("../../../Interface/Button");
				if (btn != null){
					btn.Text = "Renvoyer du personnel,\n + 100 000€/an , - 3% de réputation";
				}
				Button btn2 = GetNode<Button>("../../../Interface/Button2");
				if (btn2 != null){
					btn2.Text = "Engager du personnel,\n - 100 000€/an , + 3% de réputation";
				}
				Button btn3 = GetNode<Button>("../../../Interface/Button3");
				if (btn3 != null){
					btn3.Text = "Partenariat avec une entreprise,\n - 50 000€ , + 5% de réputation";
				}
				Button btn4 = GetNode<Button>("../../../Interface/Button4");
				if (btn4 != null){
					btn4.Text = "Réparer le bâtiment,\n - 10 000 000€ , + 30% d'état général";
				}
			}
		}
	}
	
	/// <summary>
	/// Change la couleur du curseur de la souris en vert lorsqu'elle entre dans la zone du batiment
	/// </summary>
	public void _on_mouse_entered()
	 {
		Input.SetCustomMouseCursor(ResourceLoader.Load<Texture2D>("res://30-AerialCamera/art/sprites/hand_point_green-removeedBG.png"));
	}

	/// <summary>
	/// Remet la couleur du curseur de la souris en blanc lorsqu'elle quitte la zone du batiment
	/// </summary>
	public void _on_mouse_exited()
	{
		Input.SetCustomMouseCursor(ResourceLoader.Load<Texture2D>("res://30-AerialCamera/art/sprites/hand_point.png"));
	}
	
}
