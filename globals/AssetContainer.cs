using Godot;

public partial class AssetContainer : Node {
	public static AssetContainer Instance;

	[Export] public Godot.Collections.Dictionary<string, Resource> assets = new Godot.Collections.Dictionary<string, Resource>();

	public override void _Ready() {
		Instance = this;
	}
}
