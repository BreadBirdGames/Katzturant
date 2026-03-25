using Godot;

public struct BeatHit {
	public float Dist; // Absolute distance in seconds
	public int Beat;   // Which beat index this is closest to
}

public partial class Metronome : Node {
	[Signal]
	public delegate void BeatEventHandler(float lastBeat);

	[Export]
	public float BPM {
		get { return _bpm; }
		set {
			GD.Print("BPM set to ", value);
			if (value > 0) {
				_beatPerSec = 60 / value; // Auto update
				_bpm = value;
			}
		}
	}

	[ExportGroup("Internal")]
	[Export] public Conductor conductor;
	[Export] public AudioStreamPlayer player;

	private float _bpm = 120;
	private float _beatPerSec = 0.5f;
	private float _lastBeat = 0;
	private float _nextBeatPos;
	private int _beatIndex = -1;
	private bool _started = false;

	public override void _Ready() {
		base._Ready();
		Debug.Assert(conductor != null, "No conductor in Metronome");
	}

	// Called on level start
	public void Start() {
		_nextBeatPos = _beatPerSec;
		_started = true;
		_beatIndex = 0;
	}

	// A method where we can declare a BPM if needed
	public void Start(float newBPM) {
		BPM = newBPM;
		Start(); // Call base start
	}

	public void Stop() {
		_started = false;
	}

	// Returns how far we are from the closest beat and which beat that is, or null if not active
	public BeatHit? GetClosestBeatHit(float time) {
		if (!_started) return null;

		float distToNext = Mathf.Abs(_nextBeatPos - time);
		float distToPrev = Mathf.Abs(time - (_nextBeatPos - _beatPerSec));

		if (distToNext < distToPrev) {
			return new BeatHit { Dist = distToNext, Beat = Mathf.Max(_beatIndex + 1, 0) };
		} else {
			return new BeatHit { Dist = distToPrev, Beat = Mathf.Max(_beatIndex, 0) };
		}
	}

	public override void _Process(double delta) {
		base._Process(delta);

		float pos = conductor.GetMusicPos();

		if (pos > _nextBeatPos) {
			_lastBeat = (_lastBeat + 1) % 4; // For now we hardcode 4 time signature number
			_beatIndex++;
			_nextBeatPos += _beatPerSec;

			EmitSignal(SignalName.Beat, _lastBeat);
		}
	}
}
