using Godot;
using System;

public partial class Metronome : Node {
	[Signal]
	public delegate void BeatEventHandler(float lastBeat);

	[Export]
	public float BPM {
		get { return _bpm; }
		set {
			_beatPerSec = 60 / value; // Auto update
			_bpm = value;
		}
	}

	private float _bpm = 120;
	private float _beatPerSec;
	private float _lastBeat = 0;
	private float _nextBeatPos;

	private Referee referee;

	// Called on level start
	public void Start() {
		_nextBeatPos = _beatPerSec;
	}

	// A method where we can declare a BPM if needed
	public void Start(float newBPM) {
		BPM = newBPM;
		Start(); // Call base start
	}

	public override void _Process(double delta) {
		base._Process(delta);

		referee = Referee.Getinstance();
		GD.Print(referee);
		Debug.Assert(referee == null, "No referee in Metronome");

		float pos = referee.GetMusicPos();

		if (pos > _nextBeatPos) {
			_lastBeat = (_lastBeat + 1) % 4; // For now we hardcode 4 time signature number
			_nextBeatPos += _beatPerSec;

			EmitSignal(SignalName.Beat, _lastBeat);
		}
	}
}
