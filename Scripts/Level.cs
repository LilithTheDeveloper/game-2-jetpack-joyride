
using Godot;
using System;

public partial class Level : Node2D
{
    public static float LevelSpeed = 800f;

    private const float LEVEL_SPEED_MAX = 1500f;

    private bool gameOver = false;

    public override void _Ready()
    {
    }

    public override void _PhysicsProcess(double delta)
    {
        if (gameOver)
        {
            LevelSpeed = 500;
            return;
        }
        Position += new Vector2(-LevelSpeed * (float)delta, 0);
        Game.Instance.IncreaseDistance(1);

        float targetSpeed = Mathf.Min(LEVEL_SPEED_MAX, LevelSpeed + Game.Instance.Distance / 5000f);
        LevelSpeed = Mathf.Lerp(LevelSpeed, targetSpeed, 0.01f);
    }


    public void Stop()
    {
        gameOver = true;

    }

}
