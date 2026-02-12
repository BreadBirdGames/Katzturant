using Godot;
using Godot.Collections;

public partial class Rail : Panel {
	[ExportGroup("Internal")]
	[Export] public Control container;
	[Export] public PackedScene arrowPrefab;
	[Export] public Dictionary<Direction, Texture2D> directionIcons = new Dictionary<Direction, Texture2D>();
	[Export] public ColorRect hitMarker; // The target position where arrows should hit

	// Arrow speed is now managed by SettingsStore
	private float arrowSpeed => SettingsStore.instance.arrowSpeed;

	private Arrow arrowNode;
	private Array<Arrow> activeArrows = new Array<Arrow>();

	// Calculated values
	private float travelDistance;
	private float lookaheadTime;

	public override void _Ready() {
		base._Ready();

		Debug.Assert(arrowPrefab != null, "No arrow prefab");
		Debug.Assert(hitMarker != null, "No hit marker");

		arrowNode = arrowPrefab.Instantiate() as Arrow;
		Debug.Assert(arrowNode != null, "Arrow prefab invalid");

		// Calculate the distance arrows need to travel
		CalculateTiming();
	}

	private void CalculateTiming() {
		// Distance from spawn position (160px beyond right edge) to center of hit marker
		float hitCenter = hitMarker.Position.X + hitMarker.Size.X / 2;
		travelDistance = Size.X + 160 - hitCenter;

		// Time it takes for arrow to reach hit position
		lookaheadTime = travelDistance / arrowSpeed;

		GD.Print($"Rail timing: distance={travelDistance}px, speed={arrowSpeed}px/s, lookahead={lookaheadTime}s");
	}

	public float GetLookaheadTime() {
		return lookaheadTime;
	}

	public float GetHitPosition() {
		return hitMarker.Position.X + hitMarker.Size.X / 2;
	}

	public void AddBeat(Direction dir, float targetBeatTime) {
		if (dir == Direction.NONE) {
			return;
		}

		Arrow arrow = arrowNode.Duplicate() as Arrow;
		Debug.Assert(arrow != null, "Arrow instance invalid");

		container.AddChild(arrow);
		arrow.SetTexture(directionIcons[dir]);
		arrow.CalculateDimensions(Size);
		arrow.direction = dir;
		arrow.targetBeatTime = targetBeatTime;
		arrow.speed = -arrowSpeed; // Negative because moving left

		activeArrows.Add(arrow);
	}

	public Arrow GetClosestArrow(Direction dir, float hitPosition, float maxDistance = 100.0f) {
		Arrow closest = null;
		float closestDist = maxDistance;

		foreach (Arrow arrow in activeArrows) {
			if (arrow.direction != dir) continue;

			// Compare arrow center position with hit position
			float arrowCenter = arrow.Position.X + arrow.Size.X / 2;
			float dist = Mathf.Abs(arrowCenter - hitPosition);
			if (dist < closestDist) {
				closest = arrow;
				closestDist = dist;
			}
		}

		return closest;
	}

	public void RemoveArrow(Arrow arrow) {
		if (activeArrows.Contains(arrow)) {
			activeArrows.Remove(arrow);
			arrow.QueueFree();
		}
	}

	public override void _Process(double delta) {
		base._Process(delta);

		// Clean up arrows that have gone off screen
		for (int i = activeArrows.Count - 1; i >= 0; i--) {
			if (activeArrows[i].Position.X < -100) {
				Arrow arrow = activeArrows[i];
				activeArrows.RemoveAt(i);
				arrow.QueueFree();
			}
		}
	}
}
