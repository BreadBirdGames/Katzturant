using Godot;
using System;

// The settings manager, it manages our settings UI
// It uses the settings store to actually keep track of actual settings
public partial class SettingsManager : Control {
	// To make it globally accesible
	// SettingsStore.instance.PROPERTY = Whatever...
	public static SettingsManager instance { get; private set; }

	[Export] public bool isOpen = false;
	[Export] public Control settingsBackground;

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
		instance = this; // This is to make sure there's only ever one instance and it's US!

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
