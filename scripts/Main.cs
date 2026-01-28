using Godot;
using System;

// The main code, this is the games entry point, later for a home screen, for now just to enter the game and apply settings
public partial class Main : Node {
    public override void _Ready() {
        base._Ready();

        Node root = GetTree().Root;

        // We don't want physics as it takes up half of our frame time
        root.SetPhysicsProcess(false);
        root.SetPhysicsProcessInternal(false);
    }
}