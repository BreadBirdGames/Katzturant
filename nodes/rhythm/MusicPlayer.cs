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
	[Export] public Conductor conductor;

	public void LoadSong(AudioStream song) {
		mainPlayer.Stream = song;
		mainPlayer.VolumeDb = -80f; // Silent
		mainPlayer.Play();
	}

	public void Play() {
		mainPlayer.VolumeDb = 0f; // Full volume
		mainPlayer.Seek(0);

		EmitSignal(SignalName.Start);
	}

	public void Stop() {
		mainPlayer.Stop();

		EmitSignal(SignalName.Stopped);
	}

	public override void _Process(double delta) {
		if (conductor.started) {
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
