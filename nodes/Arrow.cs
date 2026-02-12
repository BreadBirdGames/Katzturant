using Godot;

public partial class Arrow : TextureRect {
	[Export] public float speed = -120.0f;

	public Direction direction;
	public float targetBeatTime;

	public override void _Process(double delta) {
		base._Process(delta);

		Position += new Vector2(speed * (float)delta, 0);
	}

	public void CalculateDimensions(Vector2 parentSize) {
		Position = new Vector2(
			parentSize.X,
			parentSize.Y / 2 - Size.Y / 2
		);
	}
}
