using Godot;
using Godot.Collections;

public enum Direction { NONE, UP, DOWN, LEFT, RIGHT }

[GlobalClass]
public partial class Level : Resource {
    [Export] public string name;
    [Export] public Texture2D icon;
    [Export] public AudioStream stream;
    [Export] public float bpm = 120.0f;
    [Export] public float firstBeatOffset = 0.0f; // Time in seconds until first beat in the song
    [Export] public Array<Direction> directions;
}
