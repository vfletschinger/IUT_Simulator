using Godot;
using System;

public partial class ICTC : Area3D
{

	private Label _label1;
    private Label _label2;
    private Label _label3;
    private Label _label4;
    private Label rep;
	private Label etat;
	private Label taux;

    private Label eleves;
    private Label enseignants;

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
				rep.Text = global.reputation[2].ToString();
				etat.Text = global.etat_general[2].ToString();
				taux.Text = global.taux_reussite[2].ToString();
				eleves.Text = "Nombre d'élèves : " + global.eleves[2].ToString();
				enseignants.Text = "Nombre d'enseignants : " + global.enseignants[2].ToString();
				Button btn = GetNode<Button>("../../../Interface/Button");
				if (btn != null){
					btn.Text = "Renvoyer du personnel";
				}
				Button btn2 = GetNode<Button>("../../../Interface/Button2");
				if (btn2 != null){
					btn2.Text = "Engager du personnel";
				}
				Button btn3 = GetNode<Button>("../../../Interface/Button3");
				if (btn3 != null){
					btn3.Text = "Partenariat avec une entreprise";
				}
				Button btn4 = GetNode<Button>("../../../Interface/Button4");
				if (btn4 != null){
					btn4.Text = "Réparer le bâtiment";
				}
			}
		}
	}
	
	public void _on_mouse_entered()
	 {
			GD.Print("mouse entered in ICTC");
			Input.SetCustomMouseCursor(ResourceLoader.Load<Texture2D>("res://30-AerialCamera/art/sprites/hand_point_green-removeedBG.png"));
	}

	public void _on_mouse_exited()
	{
			GD.Print("mouse exited in ICTC");
			Input.SetCustomMouseCursor(ResourceLoader.Load<Texture2D>("res://30-AerialCamera/art/sprites/hand_point.png"));
	}
	
}
