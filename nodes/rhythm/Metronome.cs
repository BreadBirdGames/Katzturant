using Godot;
using System;

public partial class Metronome : Node {
	[Signal]
	public delegate void BeatEventHandler(float lastBeat);

	[Export]
	public float BPM {
		get { return _bpm; }
		set {
			GD.Print("BPM set to ", value);
			if (_bpm > 0) {
				_beatPerSec = 60 / value; // Auto update
				_bpm = value;
			}
		}
	}

	[ExportGroup("Internal")]
	[Export] public Referee referee;
	[Export] public AudioStreamPlayer player;

	private float _bpm = 120;
	private float _beatPerSec = 0.5f;
	private float _lastBeat = 0;
	private float _nextBeatPos;

	public override void _Ready() {
		base._Ready();
		Debug.Assert(referee != null, "No referee in Metronome");
	}

	// Called on level start
	public void Start() {
		_nextBeatPos = _beatPerSec;
	}

	// A method where we can declare a BPM if needed
	public void Start(float newBPM) {
		GD.Print(newBPM);
		BPM = newBPM;
		Start(); // Call base start
	}

	public override void _Process(double delta) {
		base._Process(delta);

		float pos = referee.GetMusicPos();

		if (pos > _nextBeatPos) {
			_lastBeat = (_lastBeat + 1) % 4; // For now we hardcode 4 time signature number
			_nextBeatPos += _beatPerSec;
			player.Play();

			EmitSignal(SignalName.Beat, _lastBeat);
		}
	}
}
