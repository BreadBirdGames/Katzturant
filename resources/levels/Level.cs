using Godot;
using Godot.Collections;

public enum Direction { NONE, UP, DOWN, LEFT, RIGHT }

[GlobalClass]
public partial class Level : Resource {
    [Export] public string name;
    [Export] public Texture2D icon;
    [Export] public AudioStream stream;
    [Export] public Array<Direction> directions;
}
