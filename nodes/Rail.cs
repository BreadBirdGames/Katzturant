using Godot;
using Godot.Collections;
using System;

public partial class Rail : Panel {
	[Export] public Vector2 knife_down_offset;
	[Export] public float knife_time;
	[Export] public Control knife;

	[ExportGroup("Internal")]
	[Export] public Texture2D upTexture;
	[Export] public Texture2D downTexture;
	[Export] public Texture2D leftTexture;
	[Export] public Texture2D rightTexture;

	[Export] public Conductor conductor;

	private Vector2 knife_pos;
	private bool slicing = false;
	private bool _stopped = true;

	private Array<Direction> directions = new Array<Direction>();
	private float _virtualTime = -1f;
	private float _leadIn = 0f;

	public override void _Ready() {
		base._Ready();
		knife_pos = knife.Position;
	}

	public void Start(Array<Direction> _directions, float leadIn = 0f) {
		directions = _directions;
		_leadIn = leadIn;
		_virtualTime = 0f;
		slicing = false;
		_stopped = false;
	}

	public void Stop() {
		_stopped = true;
	}

	public void Slice() {
		slicing = true;
	}

	public override void _Process(double delta) {
		if (_stopped) return;

		Vector2 target;
		if (slicing) {
			target = knife_pos + knife_down_offset;
		} else {
			target = knife_pos;
		}

		float distance = knife_down_offset.Length();
		float speed;
		if (knife_time > 0f) {
			speed = distance / knife_time;
		} else {
			speed = distance;
		}

		knife.Position = knife.Position.MoveToward(target, speed * (float)delta);
		if (slicing && knife.Position.IsEqualApprox(target)) {
			slicing = false;
		}

		if (_virtualTime >= 0f) _virtualTime += (float)delta;
		QueueRedraw();
	}

	private Texture2D GetArrow(Direction direction) {
		switch (direction) {
			case Direction.UP:
				return upTexture;
			case Direction.DOWN:
				return downTexture;
			case Direction.LEFT:
				return leftTexture;
			case Direction.RIGHT:
				return rightTexture;
			default:
				break;
		}

		return upTexture;
	}

	private const float ScrollSpeed = 200f; // pixels per second
	private const float ArrowSize = 60f;
	private const float HitboxCenterX = 25f; // Hitbox ColorRect is 50px wide at x=0

	public override void _Draw() {
		base._Draw();

		if (directions == null || directions.Count == 0) return;

		float musicPos = conductor.GetMusicPos();
		if (musicPos < 0) {
			if (_virtualTime < 0) return;
			musicPos = _virtualTime - _leadIn;
		}

		float spb = conductor.GetSPB();
		float arrowY = (Size.Y - ArrowSize) / 2f;

		for (int i = 0; i < directions.Count; i++) {
			if (directions[i] == Direction.NONE) continue;

			float targetTime = (i + 1) * spb;
			float arrowX = HitboxCenterX + (targetTime - musicPos) * ScrollSpeed - ArrowSize / 2f;

			if (arrowX + ArrowSize / 4 < 0 || arrowX + ArrowSize / 4 > Size.X) continue;

			Texture2D texture = GetArrow(directions[i]);
			DrawTextureRect(texture, new Rect2(arrowX, arrowY, ArrowSize, ArrowSize), false);
		}
	}
}
