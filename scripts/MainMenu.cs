using Godot;

public partial class MainMenu : Control {
	[Export(PropertyHint.File, "*.tscn,")] public string loadPath;
	[Export] public Level level;

	public void _on_start_button_pressed() {
		LoadingScreen.Instance.LoadScene(loadPath, [level]);
	}

	public void _on_settings_button_pressed() {
		SettingsManager.instance.Open();
	}
	public void _on_quit_button_pressed() {
		GetTree().Quit();
	}
}

