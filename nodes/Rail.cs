using Godot;
using Godot.Collections;

public partial class Rail : Panel {
	[ExportGroup("Internal")]
	[Export] public Control container;
	[Export] public PackedScene arrowPrefab;
	[Export] public Dictionary<Direction, Texture2D> directionIcons = new Dictionary<Direction, Texture2D>();
	private Arrow arrowNode;

	public override void _Ready() {
		base._Ready();

		Debug.Assert(arrowPrefab != null, "No arrow prefab");

		arrowNode = arrowPrefab.Instantiate() as Arrow;
		Debug.Assert(arrowNode != null, "Arrow prefab invalid");
	}

	public void AddBeat(Direction dir) {
		if (dir == Direction.NONE) {
			return;
		}

		Arrow arrow = arrowNode.Duplicate() as Arrow;
		Debug.Assert(arrow != null, "Arrow instance invalid");

		container.AddChild(arrow);
		arrow.SetTexture(directionIcons[dir]);
		arrow.CalculateDimensions(Size);
	}
}
