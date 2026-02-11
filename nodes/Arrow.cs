using Godot;

[Tool]
public partial class Arrow : Node2D {
	[Export] public Sprite2D sprite;
	private Direction _direction;
	[Export]
	public Direction direction {
		get { return _direction; }
		set {
			Texture2D texture = AssetContainer.Instance.GetDirection(value);

			if (texture != null) {
				sprite.Texture = texture;
			}

			_direction = value;
		}
	}
}
