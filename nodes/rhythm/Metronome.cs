using Godot;
using System;

public partial class Metronome : Node {
	[Signal]
	public delegate void BeatEventHandler();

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


	}
}
