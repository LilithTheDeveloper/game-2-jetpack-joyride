using Godot;
using System;
using System.Collections.Generic;

public partial class LevelManager : Node
{
    [Export] public NodePath PlayerPath;
    [Export] public PackedScene SegmentScene;
    [Export] public int InitialSegments = 8;

    private List<Node2D> segments = [];
    private Node2D player;

    private bool gameOver;


    public override void _Ready()
    {
        player = GetNode<Node2D>(PlayerPath);

        Node2D lastSegment = null;
        for (int i = 0; i < InitialSegments; i++)
        {
            var seg = (Node2D)SegmentScene.Instantiate();
            AddChild(seg);

            if (lastSegment == null)
            {
                seg.Position = Vector2.Zero;
            }
            else
            {
                var exit = lastSegment.GetNode<Node2D>("ExitNode");
                seg.Position = new Vector2(exit.GlobalPosition.X, exit.GlobalPosition.Y);
                seg.Position += new Vector2(0, 0);

            }

            segments.Add(seg);
            lastSegment = seg;
        }

        Game.Instance.GameOver += OnGameOver;
    }

    public override void _Process(double delta)
    {
        var firstSegment = segments[0];
        var exit = firstSegment.GetNode<Node2D>("ExitNode");

        // Check if player passed the segment

        var segmentWidth = exit.GlobalPosition.X + exit.Position.X;
        if (player.GlobalPosition.X > segmentWidth)
        {
            var lastSegment = segments[^1];
            var lastExit = lastSegment.GetNode<Node2D>("ExitNode");

            // Place first segment at the next segment's exit
            firstSegment.GlobalPosition = lastExit.GlobalPosition;

            segments.RemoveAt(0);
            segments.Add(firstSegment);
        }

        if (gameOver)
        {
            foreach (Node2D seg in segments)
            {
                if (seg is Level l)
                {
                    l.Stop();
                }

            }
        }
    }

    public override void _ExitTree()
    {
        if (Game.Instance != null)
        {
            Game.Instance.Disconnect(Game.SignalName.GameOver, new Callable(this, nameof(OnGameOver)));
        }
    }


    public void OnGameOver(bool isGameOver)
    {
        gameOver = isGameOver;
    }




}


