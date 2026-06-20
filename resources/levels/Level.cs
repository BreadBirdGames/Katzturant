using Godot;
using Godot.Collections;

public enum Direction {
    NONE,
    UP,
    DOWN,
    LEFT,
    RIGHT
}

[GlobalClass]
public partial class Level : Resource {
    [Export] public float bpm = 120.0f;
    [Export] public Array<Direction> directions;
    [Export] public int firstBeatOffset = 8;
    [Export] public Texture2D icon;
    [Export] public string name;
    [Export] public AudioStream stream;
}