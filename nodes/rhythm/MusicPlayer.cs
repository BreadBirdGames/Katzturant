using Godot;

// This node plays a music stream and reports it's state through the top signals
public partial class MusicPlayer : Node {
	[Signal]
	public delegate void StartEventHandler();
	[Signal]
	public delegate void StoppedEventHandler();
	[Signal]
	public delegate void TickEventHandler(float time);

	[ExportGroup("Internal")]
	[Export] public AudioStreamPlayer mainPlayer;

	public void LoadSong(AudioStream song) {
		ResourceLoader.Load(song.ResourcePath);
		GD.Load(song.ResourcePath);

		mainPlayer.Stream = song;
		mainPlayer.VolumeDb = -80f; // Silent
		mainPlayer.Play();

		mainPlayer.Playing = false;
	}

	public void Play() {
		mainPlayer.VolumeDb = 0f; // Full volume
		mainPlayer.Play(0);

		EmitSignal(SignalName.Start);
	}

	public void Stop() {
		mainPlayer.Stop();

		EmitSignal(SignalName.Stopped);
	}

	public override void _Process(double delta) {
		if (mainPlayer.Playing) {
			EmitSignal(
				SignalName.Tick,
				mainPlayer.GetPlaybackPosition() +
				AudioServer.GetTimeSinceLastMix()
			);
		} else {
			EmitSignal(SignalName.Tick, -1);
		}
	}
}
