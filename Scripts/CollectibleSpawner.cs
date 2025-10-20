using Godot;
using System;
using System.Collections.Generic;

public partial class CollectibleSpawner : Node2D
{

    [Export] public Node2D collectibleOrigin;

    private List<PackedScene> collectibles = [];
    private List<Collectable> instancedCollectibles = [];

    [Export] public PackedScene obstacle;
    [Export] public Node2D obstacleOrigin;
    [Export] public PackedScene patter1;
    [Export] public PackedScene patter2;


    private int[,] pattern1 =
    {
        {1,1,1,1},
        {1,0,0,0},
        {1,0,0,0},
        {1,0,0,0},
    };

    private int[,] pattern2 =
    {
        {0,0,0,1},
        {0,0,1,0},
        {0,1,0,0},
        {1,0,0,0},
    };


    public float spawnDelay = 1.5f;
    private float timer = 0f;

    private float obstacleTimer = 0f;
    public float obstacleSpawnDelay = 3f;

    public override void _Ready()
    {
        collectibles.Add(GD.Load<PackedScene>("res://Scenes/Crystal.tscn"));

    }

    public override void _Process(double delta)
    {
        timer += (float)delta;
        obstacleTimer += (float)delta;

        if (timer >= spawnDelay)
        {
            timer = 0f;
            int index = (int)(GD.Randi() % collectibles.Count);
            SpawnCollectible(collectibles[0], patter1);
        }
        if (obstacleTimer >= obstacleSpawnDelay)
        {
            obstacleTimer = 0f;
            SpawnObstacle();

        }
    }

    private void SpawnObstacle()
    {
        var pos = new Vector2(obstacleOrigin.GlobalPosition.X, obstacleOrigin.GlobalPosition.Y);
        var instance = (Node2D)obstacle.Instantiate();
        AddChild(instance);
        instance.GlobalPosition = pos;
    }

    public void SpawnCollectible(PackedScene collectible, PackedScene pattern)
    {
        var patternInstance = (Node2D)pattern.Instantiate();
        AddChild(patternInstance);
        patternInstance.GlobalPosition = collectibleOrigin.GlobalPosition;

        foreach (Node child in patternInstance.GetChildren())
        {
            if (child is Node2D marker)
            {
                var collectibleInstance = (Node2D)collectible.Instantiate();
                AddChild(collectibleInstance);

                collectibleInstance.GlobalPosition = marker.GlobalPosition;
            }
        }

        patternInstance.QueueFree();
    }

    public void SpawnCollectibles(PackedScene collectible, int[,] pattern)
    {
        var startPos = new Vector2(-32, 32);
        var width = 16 * 4;

        for (int i = 0; i < pattern.GetLength(0); i++)
        {
            for (int j = 0; j < pattern.GetLength(1); j++)
            {
                if (pattern[i, j] == 1)
                {
                    var instance = (Node2D)collectible.Instantiate();
                    if (instance is Collectable c)
                    {
                        var xOffset = i * width + collectibleOrigin.GlobalPosition.X + startPos.X;
                        var yOffset = j * width + collectibleOrigin.GlobalPosition.Y + startPos.Y;
                        AddChild(c);
                        c.Position = new Vector2(xOffset, yOffset);
                    }
                }
            }
        }

    }


}
