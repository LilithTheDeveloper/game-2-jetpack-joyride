using Godot;
using System;

public partial class PlayerController : CharacterBody2D
{

    private AnimatedSprite2D sprite2D;

    public int FlyPower { get; set; } = 600;
    public int MaxSpeed { get; set; } = 400;
    public int MovementSpeed { get; set; } = 300;
    public float Gravity = 1000f;
    public bool flying = false;

    private float verticalVelocity = 0f;
    private float desiredVelocity = 0f;

    //clamps
    private float maxAcceleration = 800f;
    private float decelleration = 20f;

    public bool isDead = false;


    int health = 1;

    public override void _Ready()
    {
        sprite2D = GetNode<AnimatedSprite2D>("Sprite");
    }

    public void GetInput(double delta)
    {
        float dt = (float)delta;

        flying = Input.IsActionPressed("jump");
        verticalVelocity += Gravity * dt;

        desiredVelocity = flying ? -FlyPower : Gravity;

        verticalVelocity = Mathf.Lerp(verticalVelocity, desiredVelocity, 5f * dt);

        verticalVelocity = Mathf.Clamp(verticalVelocity, -MaxSpeed, MaxSpeed);
        Velocity = new Vector2(0, verticalVelocity);
    }

    //_Process is the Update Function for processing data not related to physics
    public override void _Process(double delta)
    {
        var screenHeight = GetViewportRect().Size.Y;
        if (Position.Y > screenHeight) Position = Vector2.Zero;
        sprite2D.Play();
        if (IsOnFloor())
        {
            sprite2D.Animation = "Walking";
        }
        else
        {
            sprite2D.Animation = "Flying";
        }


        if (health <= 0)
        {
            isDead = true;
            Game.Instance.SetGameOver();
        }
    }


    public override void _PhysicsProcess(double delta)
    {
        GetInput(delta);
        MoveAndSlide();
    }


    public void Hurt(int damage)
    {
        health -= damage;
        GD.Print("This happesn");
    }

}
