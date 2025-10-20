using Godot;
using System;

public partial class Obstacle : Area2D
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
        if (body is PlayerController player)
        {
            player.Hurt(1);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += new Vector2(-Level.LevelSpeed * (float)delta, 0);
    }
}
