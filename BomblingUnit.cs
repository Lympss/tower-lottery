using Godot;
using System;
using System.Security.Cryptography.X509Certificates;

public partial class BomblingUnit : CharacterBody2D
{
	[Export]
	public Node2D[] Waypoint;
	int  current_Waypoint = 0;

	public const float Speed = 300.0f;

	public override void _Process(double delta)
	{
		Position = Position.MoveToward(Waypoint[current_Waypoint].Position, Speed * (float)delta);
        if (Position.DistanceTo(Waypoint[current_Waypoint].Position) < 5f)
		{
			current_Waypoint ++;

			if (current_Waypoint >= Waypoint.Length)
			{
				QueueFree();
				return;
			}
		}
	}
}
