using Godot;

// The main game start code, more or less just relays stuff
public partial class Kitchen : DataScene {
    [Export] public Conductor conductor;
    [Export] public Timer startDelay;
    private Level level;

    public override void _Ready() {
        base._Ready();

        Debug.Assert(conductor != null, "Kitchen has no Conductor");
    }

    public override void Setup(Godot.Collections.Array<Variant> data) {
        Debug.Assert(data.Count == 1, "Passed level data params != 1");

        Level data_level = (Level)data[0]; // We assume the first passed data param is a Level
        Debug.Assert(data_level != null, "Level data invalid");

        level = data_level;

        GD.Print($"Kitchen: Starting level {level.name}");
        conductor.StartSong(level);
    }

    public void _on_start_delay_timeout() {
        GD.Print("Starting kitchen with level ", level.name);
        conductor.StartSong(level);
    }
}