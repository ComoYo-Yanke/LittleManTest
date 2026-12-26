using Godot;
using System;
using System.Diagnostics.CodeAnalysis;

public partial class Player : Sprite2D
{
    
    public override void _Ready()
    {
        
        GD.Print(GetTree());
    }

    public override void _Input(InputEvent @event)
    {
        if(@event.IsClass("InputEventKey"))
        {
            
        }
        else if(@event.IsClass("InputEventMouseButton"))
        {
            
        }
        
    }


}
