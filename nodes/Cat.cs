using Godot;

public partial class Cat : TextureRect {
	[Export] public AnimationPlayer player;
	[Export] public Conductor conductor;
	Direction lastDir;

	public override void _Ready() {
		player.Play("idle");
	}

	public void _on_button_caster_clicked(Direction dir) {
		if (!conductor.playing) return;

		if (player.CurrentAnimation == "idle") {
			PlayDirectionally(dir);
		} else {
			lastDir = dir; // Next frame!
		}
	}

	private void PlayDirectionally(Direction dir) {
		switch (dir) {
			case Direction.UP:
				player.Play("up");
				break;
			case Direction.DOWN:
				player.Play("down");
				break;
			case Direction.LEFT:
				player.Play("left");
				break;
			case Direction.RIGHT:
				player.Play("right");
				break;
			default: break;
		}
	}

	public void _on_animation_player_animation_finished(string anim_name) {
		if (lastDir != Direction.NONE) {
			PlayDirectionally(lastDir);
			lastDir = Direction.NONE;
		} else {
			player.Play("idle");
		}
	}
}
