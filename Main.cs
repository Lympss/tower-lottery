using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks.Dataflow;

public partial class Main : Node2D
{
	[Export]
	public PackedScene SniperScene {get; set;}

	public override void _Input(InputEvent @event)
	{
    // Mouse in viewport coordinates.
		if (@event is InputEventMouseButton mouseButton)
		{
			if(mouseButton.Pressed && mouseButton.ButtonIndex == MouseButton.Left)
			{
				SniperUnit Sniper = SniperScene.Instantiate<SniperUnit>();
				Sniper.Position = mouseButton.Position;
				AddChild(Sniper);
			}
		}
	}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
}
