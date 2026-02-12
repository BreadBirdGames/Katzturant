using Godot;

public partial class Arrow : TextureRect {
	public float speed; // Set by Rail when spawned

	public Direction direction;
	public float targetBeatTime;

	public override void _Process(double delta) {
		base._Process(delta);

		Position += new Vector2(speed * (float)delta, 0);
	}

	public void CalculateDimensions(Vector2 parentSize) {
		Position = new Vector2(
			parentSize.X + 160 - Size.X / 2, // Spawn at far right of container (160px beyond rail)
			parentSize.Y / 2 - Size.Y / 2 // Center arrow vertically
		);
	}
}
