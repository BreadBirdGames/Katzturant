using Godot;
using System;

public enum Difficulty {
    EASY,
    MEDIUM,
    HARD
}

// The settings store, this keeps track of our settings,
// We only want it to:
// 1. keep track of settings,
// 2. maybe tell other nodes on change
// 3. modify engine settings to keeps up (E.g set volume based on it's own )
// (SO, difficulty is up to conductors to keep track of for example)
// In the future we may want to expand it to also save and load them from the file system
public partial class SettingsStore : Node {
    // To make it globally accesible
    // SettingsStore.instance.PROPERTY = Whatever...
    public static SettingsStore instance { get; private set; }
    public override void _Ready() {
        instance = this;
    }


    // Our settings
    public Difficulty difficulty;
    public int errorMargin;
    public float arrowSpeed = 200.0f; // Pixels per second
}
