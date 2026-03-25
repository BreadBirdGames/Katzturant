using Godot;

// The main game start code, more or less just relays stuff
public partial class Kitchen : DataScene {
    [Export] public Conductor conductor;
    [Export] public Level level;
    [Export(PropertyHint.File, "*.tscn,")] public string loadPath;

    public override void _Ready() {
        base._Ready();

        Debug.Assert(conductor != null, "Kitchen has no Conductor");

        if (level != null) {
            Setup([level]);
        }
    }

    public void Replay() {
        // We assume to always be the last scene, might want to replace later.
        LoadingScreen.Instance.LoadScene(loadPath, [level]);
    }

    public override void Setup(Godot.Collections.Array<Variant> data) {
        Debug.Assert(data.Count == 1, "Passed level data params != 1");

        Level data_level = (Level)data[0]; // We assume the first passed data param is a Level
        Debug.Assert(data_level != null, "Level data invalid");

        level = data_level;
        GD.Print("Starting kitchen with level ", level.name);
        conductor.StartSong(level);
    }
}