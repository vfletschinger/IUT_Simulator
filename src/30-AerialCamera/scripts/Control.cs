using Godot;
using System;

public partial class Control : Godot.Control
{
	private Label moneyLabel;
	private Panel backgroundPanel;

	public Global global;
	private const float incrementSpeed = 20000.0f; // Vitesse d'incrémentation

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		global = (Global)GetNode("/root/Global");
		moneyLabel = GetNode<Label>("MoneyPanel/Amount");
		backgroundPanel = GetNode<Panel>("MoneyPanel");
		UpdateMoneyDisplay();
		UpdatePanelColor();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{	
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

	public void AddMoney(float amount)
	{
		global.targetMoney += amount;
	}

	public void RemoveMoney(float amount)
	{
		global.targetMoney -= amount;
	}

	private void UpdateMoneyDisplay()
	{
		moneyLabel.Text = Mathf.FloorToInt(global.currentMoney).ToString();
	}

	private void UpdatePanelColor()
	{
		Color color = global.currentMoney < 0 ? new Color(0.89f, 0, 0.223f, 1) : new Color(0, 0.816f, 0.239f, 1);		var styleBox = (StyleBoxFlat)backgroundPanel.GetThemeStylebox("panel").Duplicate();
		styleBox.BgColor = color;
				GD.Print("Changing colors to: " + color);

		backgroundPanel.AddThemeStyleboxOverride("panel", styleBox);
	}
}
