using Godot;

public partial class Metronome : Node {
	private float _bpm;

	[Export] public float Bpm {
		get { return _bpm; }
		set {
			if (ClockTimer != null) {
				ClockTimer.WaitTime = 60 / Bpm;
			}
			_bpm = value;
		}
	}
	
	[ExportGroup("Components")]
	[Export]
	public Timer ClockTimer;
	[Export]
	public AudioStreamPlayer SoundPlayer;

	public override void _Ready() {
		ClockTimer.WaitTime = 60 / Bpm;
		ClockTimer.Start();
	}

	public void OnBeat() {
		GD.Print("OnBeat");
		SoundPlayer.Play();
	}
}
