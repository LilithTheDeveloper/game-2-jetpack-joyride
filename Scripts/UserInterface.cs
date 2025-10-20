using Godot;
using System;

public partial class UserInterface : CanvasLayer
{
    Label crystalsContent;
    Label distanceContent;

    Label crystalsAchieved;
    Label distanceAchieved;
    Label gameOverText;


    public override void _Ready()
    {
        crystalsContent = GetNode<Label>("lblCrystalsContent");
        distanceContent = GetNode<Label>("lblDistanceContent");
        crystalsAchieved = GetNode<Label>("lblCrystalsAchieved");
        distanceAchieved = GetNode<Label>("lblDistanceAchieved");
        gameOverText = GetNode<Label>("lblGameOver");

        SetGameOverVisibility(false);

        Game.Instance.ScoreChanged += OnScoreChanged;
        Game.Instance.DistanceChanged += OnDistanceChanged;
        Game.Instance.GameOver += OnGameOver;
    }

    private void OnScoreChanged(int newScore)
    {
        crystalsContent.Text = $"{newScore}";
    }
    private void OnDistanceChanged(int newScore)
    {
        distanceContent.Text = $"{newScore / 64}m";
    }

    private void OnGameOver(bool isGameOver)
    {
        SetGameOverVisibility(isGameOver);
        crystalsAchieved.Text = $"Crystals {Game.Instance.Score}";
        distanceAchieved.Text = $"Distance Achieved {Game.Instance.Distance / 64}m";
    }

    private void SetGameOverVisibility(bool isGameOver)
    {
        crystalsContent.Visible = !isGameOver;
        distanceContent.Visible = !isGameOver;

        gameOverText.Visible = isGameOver;
        crystalsAchieved.Visible = isGameOver;
        distanceAchieved.Visible = isGameOver;
    }

    public override void _ExitTree()
    {
        if (Game.Instance != null)
        {
            Game.Instance.ScoreChanged -= OnScoreChanged;
            Game.Instance.DistanceChanged -= OnDistanceChanged;
            Game.Instance.GameOver -= OnGameOver;
        }
    }
}
