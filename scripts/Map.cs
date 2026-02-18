using Godot;
using System;

public partial class Map : Control {
	[Export] Control popup;
	[Export] Label LevelNum;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready() {
		popup.Hide();
	}

	public void _on_close_button_pressed() {
		popup.Hide();
	}

	public void _on_level_1_pressed() {
		popup.Show();
		LevelNum.Text = "Level 1";
	}
	public void _on_level_2_pressed() {
		popup.Show();
		LevelNum.Text = "Level 2";
	}
	public void _on_level_3_pressed() {
		popup.Show();
		LevelNum.Text = "Level 3";
	}
	public void _on_level_4_pressed() {
		popup.Show();
		LevelNum.Text = "Level 4";
	}
	public void _on_level_5_pressed() {
		popup.Show();
		LevelNum.Text = "Level 5";
	}
	public void _on_level_6_pressed() {
		popup.Show();
		LevelNum.Text = "Level 6";
	}
	public void _on_level_7_pressed() {
		popup.Show();
		LevelNum.Text = "Level 7";
	}


}
