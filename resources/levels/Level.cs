using Godot;
using Godot.Collections;

public enum Direction { NONE, UP, DOWN, LEFT, RIGHT, DEVSUMBIT }

[GlobalClass]
public partial class Level : Resource {
    [Export] public string name;
    [Export] public Texture2D icon;
    [Export] public AudioStream stream;
    [Export] public float bpm = 120.0f;
    [Export] public int firstBeatOffset = 8;
    [Export] public Array<Direction> directions;
}
