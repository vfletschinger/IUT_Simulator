using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// Classe globale utilisée pour gérer les paramètres, scènes et les dfférentes données partagées dans le jeu
/// </summary>
public partial class Global : Node
{
    // Scènes préchargées pour un accès rapide
    private PackedScene menuScenePacked;
    private PackedScene paramScenePacked;
    private PackedScene infoScenePacked; 
    private PackedScene recapEndScenePacked; 
    private PackedScene explication1ScenePacked; 
    private PackedScene explication2ScenePacked; 
    private PackedScene explication3ScenePacked; 
    private PackedScene licenceScenePacked; 

    // Instances des scènes pour gérer leur état dans le jeu
    private Node menuInstance;
    private Node paramInstance;
    private Node infoInstance; 
    private Node recapEndInstance; 
    private Node explication1Instance;
    private Node explication2Instance;
    private Node explication3Instance;
    private Node licenceInstance;

    // Différentes données globales du jeu
    public int[] eleves = {98,103,101,112,90};
    public int[] enseignants = {30,25,23,35,28};
    public int[] reputation = {45,60,48,73,51};
    public int[] etat_general = {30,40,32,42,48};
    public int[] taux_reussite = {70,66,62,79,75};
    public int gain = 0; // Gain accumulé durant le tour actuel 
    public int startLVL_eleves = 0; // Nombre initial d'élèves
    public int startLVL_money = 0; // Argent initial

    // Valeurs par défaut pour les jauges
    public int startLVL_reputation = 50;
    public int startLVL_etat_general = 50;
    public int startLVL_taux_reussite = 50;
    public int sonValue; // Volume de la musique 
    private int niveau; // Niveau actuel du jeu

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

    /// <summary>
    /// Affiche le menu si il n'est pas déjà instancié.
    /// </summary>
    public void ShowMenu()
    {
        if (menuInstance == null)
        {
            menuInstance = menuScenePacked.Instantiate();
            GetTree().Root.AddChild(menuInstance);
        }
    }

    /// <summary>
    /// Affiche les paramètres si ils ne sont pas déjà instanciés.
    /// </summary>
    public void ShowParam()
    {
        if (paramInstance == null)
        {
            paramInstance = paramScenePacked.Instantiate();
            GetTree().Root.AddChild(paramInstance);
        }
    }

    /// <summary>
    /// Affiche les informations du niveau passé si elles ne sont pas déjà instanciées.
    /// </summary>
    public void showInformationNiveau()
    {
        if (infoInstance == null)
        {
            infoInstance = infoScenePacked.Instantiate();
            GetTree().Root.AddChild(infoInstance);
            gain += 10000;
        }
    }

    /// <summary>
    /// Affiche les informations de la partie en fin de jeu si elles ne sont pas déjà instanciées.
    /// </summary>
    public void showInformationEnd()
    {
        if (recapEndInstance == null)
        {
            recapEndInstance = recapEndScenePacked.Instantiate();
            GetTree().Root.AddChild(recapEndInstance);
        }
    }


    /// <summary>
    /// Affiche la première partie des explication si elle n'est pas déjà instanciée.
    /// </summary>
    public void showExplication1()
    {
        if (explication1Instance == null)
        {
            explication1Instance = explication1ScenePacked.Instantiate();
            GetTree().Root.AddChild(explication1Instance);
        }
    }

    /// <summary>
    /// Affiche la deuxième partie des explication si elle n'est pas déjà instanciée.
    /// </summary>
    public void showExplication2()
    {
        if (explication2Instance == null)
        {
            explication2Instance = explication2ScenePacked.Instantiate();
            GetTree().Root.AddChild(explication2Instance);
        }
    }

    /// <summary>
    /// Affiche la troisième partie des explication si elle n'est pas déjà instanciée.
    /// </summary>
    public void showExplication3()
    {
        if (explication3Instance == null)
        {
            explication3Instance = explication3ScenePacked.Instantiate();
            GetTree().Root.AddChild(explication3Instance);
        }
    }

    /// <summary>
    /// Affiche la licence si elle n'est pas déjà instanciée.
    /// </summary>
    public void showLicence()
    {
        if (licenceInstance == null)
        {
            licenceInstance = licenceScenePacked.Instantiate();
            GetTree().Root.AddChild(licenceInstance);
        }
    }






    /// <summary>
    /// Supprime la scène du menu du menu principal si elle est instanciée.
    /// </summary>
    public void HideMenu()
    {
        if (menuInstance != null)
        {
            menuInstance.QueueFree();
            menuInstance = null;
        }
    }

    /// <summary>
    /// Supprime la scène des paramètres du menu principal si elle est instanciée.
    /// </summary>
    public void HideParametres()
    {
        if (paramInstance != null)
        {
            paramInstance.QueueFree();
            paramInstance = null;
        }
    }

    /// <summary>
    /// Supprime la scène des information du dernier niveau du menu principal si elle est instanciée.
    /// </summary>
    public void HideInformationNiveau()
    {
        if (infoInstance != null)
        {
            infoInstance.QueueFree();
            infoInstance = null;
        }
    }

    /// <summary>
    /// Supprime la scène des informations de la partie du menu principal si elle est instanciée.
    /// </summary>
    public void HideInformationEnd()
    {
        if (recapEndInstance != null)
        {
            recapEndInstance.QueueFree();
            recapEndInstance = null;
        }
    }

    /// <summary>
    /// Supprime la scène de la première aprtie des explications du menu principal si elle est instanciée.
    /// </summary>
    public void HideExplication1()
    {
        if (explication1Instance != null)
        {
            explication1Instance.QueueFree();
            explication1Instance = null;
        }
    }

    /// <summary>
    /// Supprime la scène de la deuxième partie des explications du menu principal si elle est instanciée.
    /// </summary>
    public void HideExplication2()
    {
        if (explication2Instance != null)
        {
            explication2Instance.QueueFree();
            explication2Instance = null;
        }
    }

    /// <summary>
    /// Supprime la scène de la troisème partie des explications du menu principal si elle est instanciée.
    /// </summary>
    public void HideExplication3()
    {
        if (explication3Instance != null)
        {
            explication3Instance.QueueFree();
            explication3Instance = null;
        }
    }

    /// <summary>
    /// Supprime la scène de la licence du menu principal si elle est instanciée.
    /// </summary>
    public void HideLicence()
    {
        if (licenceInstance != null)
        {
            licenceInstance.QueueFree();
            licenceInstance = null;
        }
    }





    /// <summary>
    /// Réduit l'état général des bâtiments à chaque tour.
    /// </summary>
    public void diminueEtatGeneral(){
        for (int i = 0; i< niveau; i++){
            etat_general[i]-=5;
            if (etat_general[i]<0){
                etat_general[i]=0;
            }
        }
    }


    // Méthodes pour définir ou récupérer des valeurs globales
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
