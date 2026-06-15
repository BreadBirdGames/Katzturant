using Godot;

public partial class MainMenu : Control {
    [Export] public Label hsLabel;
    [Export] public Level level;
    [Export(PropertyHint.File, "*.tscn,")] public string loadPath;

    public override void _Ready() {
        if (level != null) {
            var score = ScoreManager.Instance.GetLevelScore(ResourceUid.PathToUid(level.ResourcePath));
            if (score != null) hsLabel.Text = $"Highscore: {score.score}";
            else
                hsLabel.Hide();
        }
    }

    public void _on_start_button_pressed() {
        LoadingScreen.Instance.LoadScene(loadPath, [level]);
    }

    public void _on_settings_button_pressed() {
        SettingsManager.Instance.Open();
    }

    public void _on_quit_button_pressed() {
        GetTree().Quit();
    }
}