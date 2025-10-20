using Godot;
using System;

public partial class Menu : CanvasGroup
{

    Button startGame;
    Button exitGame;

    public override void _Ready()
    {
        startGame = GetNode<Button>("StartButton");
        exitGame = GetNode<Button>("ExitButton");


        startGame.Pressed += () =>
        {
            GetTree().ChangeSceneToFile("res://Scenes/Main.tscn");
        };
        exitGame.Pressed += () =>
        {
            GetTree().Quit();
        };
    }

}
