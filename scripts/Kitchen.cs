using Godot;
using Godot.Collections;

// The main game start code, more or less just relays stuff
public partial class Kitchen : DataScene {
    [Export] public Conductor conductor;
    [Export] public Level level;

    private bool _setup = false;

    public override void _Ready() {
        base._Ready();

        Debug.Assert(conductor != null, "Kitchen has no Conductor");

        if (level != null && !_setup) Setup([level]);
    }

    public void Replay() {
        LoadingScreen.Instance.LoadScene(SceneFilePath, [level]);
    }

    public override void Setup(Array<Variant> data) {
        _setup = true;

        Debug.Assert(data.Count == 1, "Passed level data params != 1");

        var dataLevel = (Level)data[0]; // We assume the first passed data param is a Level
        level = dataLevel;

        GD.Print("Starting kitchen with level ", level.name);
        conductor.StartSong(level);
    }
}