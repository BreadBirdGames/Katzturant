using Godot;

public partial class AssetContainer : Node {
	public static AssetContainer Instance;

	[Export] public Godot.Collections.Dictionary<string, Resource> assets = new Godot.Collections.Dictionary<string, Resource>();

	public override void _Ready() {
		Instance = this;
		GD.Print(assets);
	}

	public Texture2D GetDirection(Direction direction) {
		switch (direction) {
			case Direction.NONE:
				return assets["up"] as Texture2D;
			case Direction.UP:
				return assets["up"] as Texture2D;
			case Direction.DOWN:
				return assets["down"] as Texture2D;
			case Direction.LEFT:
				return assets["left"] as Texture2D;
			case Direction.RIGHT:
				return assets["right"] as Texture2D;
		}

		return assets["up"] as Texture2D;
	}
}
