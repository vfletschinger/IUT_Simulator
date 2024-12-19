using Godot;
using System;
using System.Collections.Generic;

public partial class Global : Node
{
    private PackedScene menuScenePacked;
    private PackedScene paramScenePacked;
    private PackedScene infoScenePacked; 
    private PackedScene recapEndScenePacked; 
    private PackedScene explication1ScenePacked; 
    private PackedScene explication2ScenePacked; 
    private PackedScene explication3ScenePacked; 
    private PackedScene licenceScenePacked; 
    private Node menuInstance;
    private Node paramInstance;
    private Node infoInstance; 
    private Node recapEndInstance; 
    private Node explication1Instance;
    private Node explication2Instance;
    private Node explication3Instance;
    private Node licenceInstance;

    public int[] eleves = {98,103,101,112,90};
    public int[] enseignants = {30,25,23,35,28};
    public int[] reputation = {45,60,48,73,51};
    public int[] etat_general = {30,40,32,42,48};
    public int[] taux_reussite = {70,66,62,79,75};
    public int gain = 0;

    public int startLVL_eleves = 0;
    public int startLVL_money = 0;

    public int startLVL_reputation = 50;
    public int startLVL_etat_general = 50;
    public int startLVL_taux_reussite = 50;
    public int sonValue; 
    private int niveau;

    public float currentMoney = 0;
	public float targetMoney = 50000;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        // Charger la scène (si nécessaire)
        menuScenePacked = (PackedScene)ResourceLoader.Load("res://30-AerialCamera/menu.tscn");
        paramScenePacked = (PackedScene)ResourceLoader.Load("res://30-AerialCamera/parametres.tscn");
        infoScenePacked = (PackedScene)ResourceLoader.Load("res://30-AerialCamera/LVLRecapScreen.tscn");
        recapEndScenePacked = (PackedScene)ResourceLoader.Load("res://30-AerialCamera/lvlendscreen.tscn");
        explication1ScenePacked = (PackedScene)ResourceLoader.Load("res://30-AerialCamera/explication1.tscn");
        explication2ScenePacked = (PackedScene)ResourceLoader.Load("res://30-AerialCamera/explication2.tscn");
        explication3ScenePacked = (PackedScene)ResourceLoader.Load("res://30-AerialCamera/explication3.tscn");
        licenceScenePacked = (PackedScene)ResourceLoader.Load("res://30-AerialCamera/licence.tscn");
        sonValue = 100;

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public void ShowMenu()
    {
        if (menuInstance == null)
        {
            menuInstance = menuScenePacked.Instantiate();
            GetTree().Root.AddChild(menuInstance);
        }
    }

    public void ShowParam()
    {
        if (paramInstance == null)
        {
            paramInstance = paramScenePacked.Instantiate();
            GetTree().Root.AddChild(paramInstance);
        }
    }

    public void showInformationNiveau()
    {
        if (infoInstance == null)
        {
            infoInstance = infoScenePacked.Instantiate();
            GetTree().Root.AddChild(infoInstance);
            gain += 10000;
        }
    }

    public void showInformationEnd()
    {
        if (recapEndInstance == null)
        {
            recapEndInstance = recapEndScenePacked.Instantiate();
            GetTree().Root.AddChild(recapEndInstance);
        }
    }

    public void showExplication1()
    {
        if (explication1Instance == null)
        {
            explication1Instance = explication1ScenePacked.Instantiate();
            GetTree().Root.AddChild(explication1Instance);
        }
    }

    public void showExplication2()
    {
        if (explication2Instance == null)
        {
            explication2Instance = explication2ScenePacked.Instantiate();
            GetTree().Root.AddChild(explication2Instance);
        }
    }

    public void showExplication3()
    {
        if (explication3Instance == null)
        {
            explication3Instance = explication3ScenePacked.Instantiate();
            GetTree().Root.AddChild(explication3Instance);
        }
    }

    public void showLicence()
    {
        if (licenceInstance == null)
        {
            licenceInstance = licenceScenePacked.Instantiate();
            GetTree().Root.AddChild(licenceInstance);
        }
    }



    public void HideMenu()
    {
        if (menuInstance != null)
        {
            menuInstance.QueueFree();
            menuInstance = null;
        }
    }

    public void HideParametres()
    {
        if (paramInstance != null)
        {
            paramInstance.QueueFree();
            paramInstance = null;
        }
    }

    public void HideInformationNiveau()
    {
        if (infoInstance != null)
        {
            infoInstance.QueueFree();
            infoInstance = null;
        }
    }

    public void HideInformationEnd()
    {
        if (recapEndInstance != null)
        {
            recapEndInstance.QueueFree();
            recapEndInstance = null;
        }
    }

    public void HideExplication1()
    {
        if (explication1Instance != null)
        {
            explication1Instance.QueueFree();
            explication1Instance = null;
        }
    }

    public void HideExplication2()
    {
        if (explication2Instance != null)
        {
            explication2Instance.QueueFree();
            explication2Instance = null;
        }
    }

    public void HideExplication3()
    {
        if (explication3Instance != null)
        {
            explication3Instance.QueueFree();
            explication3Instance = null;
        }
    }

    public void HideLicence()
    {
        if (licenceInstance != null)
        {
            licenceInstance.QueueFree();
            licenceInstance = null;
        }
    }






    public void diminueEtatGeneral(){
        for (int i = 0; i< niveau; i++){
            etat_general[i]-=5;
            if (etat_general[i]<0){
                etat_general[i]=0;
            }
        }
    }

    public void setNiveau(int niv){
        niveau = niv; 
    }

    public void setSonValueUp(int value){
        sonValue += value;
        if (sonValue>100){
            sonValue=100;
        }
    }

    public void setSonValueDown(int value){
        sonValue -= value;
        if (sonValue<0){
            sonValue=0;
        }
    }
    
    public int getSonValue(){
        return sonValue;
    }

    public int getNiveau(){
        return niveau;
    }

    public int getMoyenneEtat(){
        int sum = 0;
        for(int i=0; i<niveau; i++){
            sum += etat_general[i];
        }
        return (int)(sum/niveau);
    }

    public int getMoyenneReputation(){
        int sum = 0;
        for(int i=0; i<niveau; i++){
            sum += reputation[i];
        }
        return (int)(sum/niveau);
    }


    public int getMoyenneReussite(){
        int sum = 0;
        for(int i=0; i<niveau; i++){
            sum += taux_reussite[i];
        }
        return (int)(sum/niveau);
    }
}
