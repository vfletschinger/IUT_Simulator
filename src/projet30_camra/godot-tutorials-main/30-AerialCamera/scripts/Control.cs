using Godot;
using System;

public partial class Control : Godot.Control
{
	private Label moneyLabel;
	private Panel backgroundPanel;

	private float currentMoney = 0;
	private float targetMoney = 0;
	private const float incrementSpeed = 500.0f; // Vitesse d'incrémentation

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		moneyLabel = GetNode<Label>("MoneyPanel/Amount");
		backgroundPanel = GetNode<Panel>("MoneyPanel");
		UpdateMoneyDisplay();
		UpdatePanelColor();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		 if (currentMoney < targetMoney)
		{
			currentMoney = Mathf.Min(currentMoney + incrementSpeed * (float)delta, targetMoney);
			UpdateMoneyDisplay();
			UpdatePanelColor();
		}
		else if (currentMoney > targetMoney)
		{
			currentMoney = Mathf.Max(currentMoney - incrementSpeed * (float)delta, targetMoney);
			UpdateMoneyDisplay();
			UpdatePanelColor();
		}
	}

	public void AddMoney(float amount)
	{
		targetMoney += amount;
	}

	public void RemoveMoney(float amount)
	{
		targetMoney -= amount;
	}

	private void UpdateMoneyDisplay()
	{
		moneyLabel.Text = Mathf.FloorToInt(currentMoney).ToString();
	}

	
	public void _on_button_pressed() {
		AddMoney(100);
		GD.Print("Money: " + currentMoney);
		UpdateMoneyDisplay();
		UpdatePanelColor();
	}	
	
	public void _on_button_2_pressed()  {
		RemoveMoney(100);
		GD.Print("Money: " + currentMoney);
		UpdateMoneyDisplay();
		UpdatePanelColor();
	}

	private void UpdatePanelColor()
	{
		Color color = currentMoney < 0 ? new Color(0.89f, 0, 0.223f, 1) : new Color(0, 0.816f, 0.239f, 1);		var styleBox = (StyleBoxFlat)backgroundPanel.GetThemeStylebox("panel").Duplicate();
		styleBox.BgColor = color;
				GD.Print("Changing colors to: " + color);

		backgroundPanel.AddThemeStyleboxOverride("panel", styleBox);
	}
}
