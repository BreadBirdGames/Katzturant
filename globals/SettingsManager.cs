using Godot;

// The settings manager, it manages our settings UI
// It uses the settings store to actually keep track of actual settings
public partial class SettingsManager : Control {
    [Export] public bool isOpen;
    [Export] public Control settingsBackground;

    // To make it globally accesible
    // SettingsStore.instance.PROPERTY = Whatever...
    public static SettingsManager Instance { get; private set; }

    // SettingsManager.instance.Open()
    public void Open() {
        isOpen = true;
        settingsBackground.Show();
    }

    // SettingsManager.instance.Close()
    public void Close() {
        isOpen = false;
        settingsBackground.Hide();
    }


    // Called when the node enters the scene tree for the first time.
    public override void _Ready() {
        Instance = this; // This is to make sure there's only ever one instance and it's US!

        Close();
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) {
    }

    // In here we can use an api like following to modify our settings
    // SettingsStore.instance.PROPERTY = Whatever...
    // Like if we want to set difficulty it's just:
    // SettingsStore.instance.difficulty = Difficulty.EASY;
}