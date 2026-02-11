using Godot;
using Godot.Collections;

// The main game start code, more or less just relays stuff
public partial class Kitchen : DataScene {
    [Export] public Level level;
    [Export] public Referee referee;

    public override void _Ready() {
        base._Ready();
    }

    public override void Setup(Variant[] data) {
        Debug.Assert(data.Length == 1, "Passed level data params != 1");
        Level data_level = (Level)data[0]; // We assume the first passed data param is a Level
        Debug.Assert(data_level == null, "Level data invalid");
        level = data_level;
        GD.Print(level);
    }
}