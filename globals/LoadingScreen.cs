using Godot;
using Godot.Collections;

public partial class LoadingScreen : Control {
	public static LoadingScreen Instance { get; private set; }

	[Signal]
	public delegate void SceneLoadedEventHandler(float lastBeat);

	[Export] public string loadingText = "Loading...";

	[ExportGroup("Internal")]
	[Export] public ProgressBar loadBar;
	[Export] public Label label;
	[Export] public Control container;

	private Array<Node> init_nodes;
	private Array<string> kill_nodes = ["Main"]; // Nodes to kill no matter what

	private string path = "";
	private Node loadedNode;
	private bool baloonLoadTime = true;
	private float progressVal = 0.0f;

	public override void _Ready() {
		Instance = this; // Singleton pattern

		init_nodes = GetTree().Root.GetChildren();

		ProjectSettings.GetSetting("");

		base._Ready();
		container.Hide();
	}

	private void _loadScene(string target) {
		GD.Print("loading", path);
		path = target;

		// Reset values and unhide
		progressVal = 0.0f;
		label.Text = loadingText;
		container.Show();
		loadBar.Show(); // JIC, an error

		// Pause everything except for us
		GetTree().Paused = true;

		// Begin load
		if (ResourceLoader.HasCached(path)) {
			string result = InstantiateScene();

			if (result != "") {
				Failed(result);
			} else {
				Finished();
			}
		} else {
			ResourceLoader.LoadThreadedRequest(path);
		}
	}

	public void LoadScene(string target) {
		baloonLoadTime = true;
		_loadScene(target);
	}

	public void LoadScene(string target, bool loadTimeExtend) {
		baloonLoadTime = loadTimeExtend;
		_loadScene(target);
	}

	public override void _Process(double delta) {
		base._Process(delta);
		if (path == "") return;

		Array progress = [];
		ResourceLoader.ThreadLoadStatus status = ResourceLoader.LoadThreadedGetStatus(path, progress);

		if (status == ResourceLoader.ThreadLoadStatus.InProgress) {
			// Set status
			progressVal = (int)progress[0] * 100;
			loadBar.Value = Mathf.Lerp(loadBar.Value, progressVal, delta);
		} else if (status == ResourceLoader.ThreadLoadStatus.Loaded) {
			if (baloonLoadTime) {
				// Finished loading, Fill bar for visuals
				loadBar.Value = Mathf.Lerp(loadBar.Value, 100.0, delta);

				if (loadBar.Value < 99) {
					return;
				}
			}

			string result = InstantiateScene();

			if (result != "") {
				Failed(result);
			} else {
				Finished();
			}
		} else if (status == ResourceLoader.ThreadLoadStatus.Failed) {
			Failed("");
		} else if (status == ResourceLoader.ThreadLoadStatus.InvalidResource) {
			Failed("Invalid resource");
		}
	}

	private string InstantiateScene() {
		PackedScene resource = ResourceLoader.LoadThreadedGet(path) as PackedScene;

		if (resource == null) {
			return "Scene not valid";
		}

		loadedNode = resource.Instantiate();
		GetTree().Root.AddChild(loadedNode);
		return "";
	}


	public void Failed(string error) {
		GD.Print("Loading failed " + error);

		// display error, hide navbar and stop loading
		path = "";
		label.Text = "Loading failed " + error;
		loadBar.Hide();
	}

	public void Finished() {
		GD.Print("finished loading ", path);

		// Unload previous scene by matching nodes to the nodes of init, excluding constant kill_nodes
		Array<Node> nodes = GetTree().Root.GetChildren();

		for (int i = 0; i < nodes.Count; i++) {
			Node node = nodes[i];
			if ((kill_nodes.Contains(node.Name) || !init_nodes.Contains(node)) && node != loadedNode) {
				node.QueueFree();
			}
		}

		// Emit signal
		EmitSignal(SignalName.SceneLoaded, path);

		// Unset temporary variables and hide
		progressVal = 0.0f;
		path = "";
		loadedNode = null;
		baloonLoadTime = true;
		label.Text = "If you see this, something's wrong";

		// Return to game
		GetTree().Paused = false;
		container.Hide();
	}
}
