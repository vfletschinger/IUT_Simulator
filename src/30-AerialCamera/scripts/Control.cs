using Godot;
using System;

/// <summary>
/// Script lié au Nœud Control du panneau affichage de l'argent
/// </summary>
public partial class Control : Godot.Control
{
	/// <summary>
	/// Label pour afficher la quantité d'argent.
	/// </summary>
	/// <value>
	/// Instance de Label.
	/// </value>
	private Label moneyLabel;

	/// <summary>
	/// Panneau de fond 
	/// </summary>
	/// <value>
	/// Instance de Panel.
	/// </value>
	private Panel backgroundPanel;

	/// <summary>
	/// Référence au nœud global.
	/// </summary>
	/// <value>
	/// Instance de Global.
	/// </value>
	public Global global;
	private const float incrementSpeed = 2000000.0f; // Vitesse d'incrémentation

	/// <summary>
	/// Vitesse d'incrémentation de l'argent.
	/// </summary>
	/// <value>
	/// Valeur constante de type float. Par exemple, 20000.0f.
	/// </value>
	private const float incrementSpeed = 20000.0f;

	/// <summary>
	/// Méthode appelée lorsque le nœud entre dans l'arbre de scène pour la première fois.
	/// </summary>
	public override void _Ready()
	{
		// Récupère le nœud global.
		global = (Global)GetNode("/root/Global");

		// Récupère le label pour afficher la quantité d'argent.
		moneyLabel = GetNode<Label>("MoneyPanel/Amount");

		// Récupère le panneau de fond pour l'affichage de l'argent.
		backgroundPanel = GetNode<Panel>("MoneyPanel");

		// Met à jour l'affichage de l'argent.
		UpdateMoneyDisplay();

		// Met à jour la couleur du panneau.
		UpdatePanelColor();
	}

	/// <summary>
	/// Méthode appelée à chaque frame. 'delta' est le temps écoulé depuis la frame précédente.
	/// </summary>
	/// <param name="delta">
	/// Temps écoulé depuis la frame précédente.
	/// </param>
	public override void _Process(double delta)
	{
		// Met à jour l'argent actuel en fonction de la cible.
		if (global.currentMoney < global.targetMoney)
		{
			global.currentMoney = Mathf.Min(global.currentMoney + incrementSpeed * (float)delta, global.targetMoney);
			UpdateMoneyDisplay();
			UpdatePanelColor();
		}
		else if (global.currentMoney > global.targetMoney)
		{
			global.currentMoney = Mathf.Max(global.currentMoney - incrementSpeed * (float)delta, global.targetMoney);
			UpdateMoneyDisplay();
			UpdatePanelColor();
		}
	}


	/// <summary>
	/// Ajoute de l'argent à la cible.
	/// </summary>
	/// <param name="amount">
	/// Montant à ajouter.
	/// </param>
	public void AddMoney(float amount)
	{
		global.targetMoney += amount;
	}

	/// <summary>
	/// Retire de l'argent de la cible.
	/// </summary>
	/// <param name="amount">
	/// Montant à retirer.
	/// </param>
	public void RemoveMoney(float amount)
	{
		global.targetMoney -= amount;
	}

	/// <summary>
	/// Met à jour l'affichage de l'argent.
	/// </summary>
	private void UpdateMoneyDisplay()
	{
		moneyLabel.Text = Mathf.FloorToInt(global.currentMoney).ToString();
	}

	/// <summary>
	/// Met à jour la couleur du panneau en fonction de la quantité d'argent actuelle.
	/// </summary>
	private void UpdatePanelColor()
	{
		// Détermine la couleur en fonction de l'argent actuel.
		Color color = global.currentMoney < 0 ? new Color(0.89f, 0, 0.223f, 1) : new Color(0, 0.816f, 0.239f, 1);

		// Met à jour la couleur de fond du panneau.
		var styleBox = (StyleBoxFlat)backgroundPanel.GetThemeStylebox("panel").Duplicate();
		styleBox.BgColor = color;
		GD.Print("Changing colors to: " + color);
		backgroundPanel.AddThemeStyleboxOverride("panel", styleBox);
	}
}
