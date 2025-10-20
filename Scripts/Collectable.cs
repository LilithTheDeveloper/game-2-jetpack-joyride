using Godot;
using System;

public partial class Collectable : Area2D
{
    private CollisionShape2D collision;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }


    public override void _Process(double delta)
    {
        if (GlobalPosition.X < -1000) QueueFree();
    }

    private void OnBodyEntered(Node2D body)
    {
        Game.Instance.IncreaseScore(1);
        QueueFree();
    }

    public override void _PhysicsProcess(double delta)
    {
        var screenHeight = GetViewportRect().Size.Y;
        var screenWidth = GetViewportRect().Size.X;
        Position += new Vector2(-Level.LevelSpeed * (float)delta, 0);
    }
}
