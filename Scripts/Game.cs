using Godot;
using System;

public partial class Game : Node2D
{
    public static Game Instance;

    [Signal] public delegate void ScoreChangedEventHandler(int newScore);
    [Signal] public delegate void DistanceChangedEventHandler(int distanceChanged);
    [Signal] public delegate void GameOverEventHandler(bool isGameOver);

    public int Score { get; private set; } = 0;
    public int Distance { get; private set; } = 0;
    public bool IsGameOver { get; private set; } = false;


    public override void _Ready()
    {
        Instance = this;
    }

    public override void _Process(double delta)
    {
        if (IsGameOver)
        {
            if (Input.IsPhysicalKeyPressed(Key.Space))
            {
                SetGameOver();
                Distance = 0;
                Score = 0;
                GetTree().ChangeSceneToFile("res://Scenes/Main.tscn");

            }
            else if (Input.IsKeyPressed(Key.Escape))
            {
                GetTree().ChangeSceneToFile("res://Scenes/Menu.tscn");
            }
        }
    }

    public void IncreaseScore(int score)
    {
        Score += score;
        EmitSignal(SignalName.ScoreChanged, Score);
    }

    public void IncreaseDistance(int distance)
    {
        Distance += distance;
        EmitSignal(SignalName.DistanceChanged, Distance);
    }

    public void SetGameOver()
    {
        if (!IsGameOver)
        {
            EmitSignal(SignalName.GameOver, true);
            IsGameOver = true;
        }
        else
        {
            EmitSignal(SignalName.GameOver, false);
            IsGameOver = false;
        }
    }

    public override void _Input(InputEvent e)
    {
        // if (e is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed)
        // {
        //     var camera = GetViewport().GetCamera2D();
        //     Vector2 worldPos = camera.GetGlobalMousePosition();

        //     var scene = GD.Load<PackedScene>("res://Scenes/Crystal.tscn");
        //     var instance = (Node2D)scene.Instantiate();
        //     instance.Position = worldPos;
        //     GetTree().CurrentScene.AddChild(instance);
        // }
    }

}
