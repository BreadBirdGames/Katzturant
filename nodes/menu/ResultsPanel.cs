using Godot;

public partial class ResultsPanel : Control {
	[Export] public Label result;
	[Export] public ScoreTracker scoreTracker;
	[Export] public Conductor conductor;
	[Export] public Kitchen kitchen;

	[Export] public Label purrfectNumLabel;
	[Export] public Label pawesomeNumLabel;
	[Export] public Label meowNumLabel;
	[Export] public Label catastrophicNumLabel;

	private bool finished;

	public override void _Ready() {
		base._Ready();

		Hide();
	}

	private void Finish() {
		purrfectNumLabel.Text = scoreTracker.purrfectCount.ToString();
		pawesomeNumLabel.Text = scoreTracker.pawesomeCount.ToString();
		meowNumLabel.Text = scoreTracker.meowCount.ToString();
		catastrophicNumLabel.Text = scoreTracker.catastrophicCount.ToString();

		conductor.StopGame();
		Show();
	}

	public void Win() {
		int scoreNum = scoreTracker.GetScore();

		result.Text = "Result: " + scoreNum + " points";

		if (!finished) {
			Score score = new Score();
			score.purrfect = scoreTracker.purrfectCount;
			score.pawesome = scoreTracker.pawesomeCount;
			score.meow = scoreTracker.meowCount;
			score.catastrophic = scoreTracker.catastrophicCount;
			score.score = scoreNum;
			score.levelUID = ResourceUid.PathToUid(kitchen.level.ResourcePath);

			ScoreManager.Instance.SetScore(
				score
			);
			finished = true;
		}

		Finish();
	}

	// TODO: Loss condition, counter of successes, less than like 10 lose
	public void Loose() {
		result.Text = "Result: you Loose...";
		Finish();
	}

	public void _on_replay_button_pressed() {
		kitchen.Replay();
	}

	public void _on_return_button_pressed() {

	}
}
