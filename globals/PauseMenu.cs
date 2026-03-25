using Godot;

public partial class PauseMenu : Control {
    public static PauseMenu Instance;

    public override void _Ready() {
        Instance = this;

        Hide();
    }

    public new void Show() {
        base.Show();
        GetTree().Paused = true;
    }

    public new void Hide() {
        base.Hide();
        GetTree().Paused = false;
    }

    public void SwitchVisible() {
        if (Visible)
            Hide();
        else
            Show();
    }


    public override void _Input(InputEvent @event) {
        if (@event.IsActionPressed("pause")) SwitchVisible();
    }

    public void _on_continue_button_pressed() {
        Hide();
    }

    public void _on_settings_button_pressed() {
        // Menu stack stuffz later
        SettingsManager.Instance.Open();
    }

    public void _on_quit_button_pressed() {
        GetTree().Quit();
    }
}