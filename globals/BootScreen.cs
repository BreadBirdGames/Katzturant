using Godot;
using System;

public partial class BootScreen : Control {
	public static BootScreen Instance;

	[ExportGroup("Internal")]
	[Export] public AnimationPlayer animationPlayer;
	[Export] public Timer timer;
	[Export] public Label errorLabel;
	[Export] public Control container;

	private bool anim_finish = false;
	private bool loaded = false;
	private bool loading = false;

	public override void _Ready() {
		Instance = this;
		base._Ready();

		LoadingManager.Instance.Failed += Failed;
		LoadingManager.Instance.Loaded += Loaded;

		errorLabel.Text = "";
		container.Hide();
	}

	public void LoadScene(string target) {
		LoadingManager.Instance.InitiateSceneLoad(target, this);

		GD.Print("Starting boot with ", target);

		loading = true;
		container.Show();
		timer.Start();
	}

	public override void _Process(double delta) {
		base._Process(delta);

		if (!LoadingManager.Instance.IsLoading() && loading == false) return;

		if (loaded == true && anim_finish == true) {
			Finish();
		}
	}

	public void _on_timer_timeout() {
		animationPlayer.Play("Fade");
	}

	public void _on_animation_player_animation_finished(string anim) {

		if (anim == "Fade") {
			anim_finish = true;
		}
	}

	public void Finish() {
		LoadingManager.Instance.Finish(this);

		loaded = false;
		anim_finish = false;
		loading = false;
		errorLabel.Text = "";

		container.Hide();
	}

	public void Loaded() {
		GD.Print("LoadingManager reports loaded");

		loaded = true;
	}

	public void Failed(string error) {
		GD.Print("Loading failed " + error);
		errorLabel.Text = error;
		loading = false;
	}
}
