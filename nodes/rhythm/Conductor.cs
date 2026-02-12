using Godot;
using System.Collections.Generic;

// The one who takes care of state and intercommunication in the rhythm system
public partial class Conductor : Node {
    [ExportGroup("Internal")]
    [Export] public MusicPlayer musicPlayer;
    [Export] public Metronome metronome;
    [Export] public Rail rail;
    [Export] public Judge judge;

    private float _play_time;
    private Level level;
    private int beat_index;

    // Lookahead system
    private Queue<(Direction dir, float beatTime)> beatQueue = new Queue<(Direction, float)>();
    private float beatInterval; // Time between beats
    private int lookaheadBeats; // How many beats ahead to spawn

    public override void _Ready() {
        base._Ready();
        Debug.Assert(musicPlayer != null, "Conductor has no MusicPlayer");
        Debug.Assert(rail != null, "Conductor has no Rail");
        Debug.Assert(judge != null, "Conductor has no Judge");
    }

    public float GetMusicPos() {
        return _play_time;
    }

    public void StartSong(Level level) {
        this.level = level;
        beat_index = 0;
        beatQueue.Clear();

        // Calculate timing
        beatInterval = 60.0f / level.bpm;
        float lookaheadTime = rail.GetLookaheadTime();
        lookaheadBeats = Mathf.CeilToInt(lookaheadTime / beatInterval);

        GD.Print($"Conductor: BPM={level.bpm}, beatInterval={beatInterval}s, lookaheadBeats={lookaheadBeats}");

        // Pre-queue the first set of beats
        for (int i = 0; i < lookaheadBeats && beat_index < level.directions.Count; i++) {
            float targetBeatTime = (beat_index + 1) * beatInterval;
            beatQueue.Enqueue((level.directions[beat_index], targetBeatTime));
            beat_index++;
        }

        musicPlayer.Play(level.stream);
        metronome.Start(level.bpm);
    }

    public void _on_music_player_tick(float time) {
        _play_time = time;

        // Spawn arrows from queue when it's time
        while (beatQueue.Count > 0) {
            var (dir, targetBeatTime) = beatQueue.Peek();

            // Spawn arrow lookaheadTime before it should hit
            float spawnTime = targetBeatTime - rail.GetLookaheadTime();

            if (_play_time >= spawnTime) {
                beatQueue.Dequeue();
                rail.AddBeat(dir, targetBeatTime);
            } else {
                break; // Not time yet
            }
        }
    }

    public void _on_metronome_beat(float lastBeat) {
        // Queue the next beat when a beat occurs
        if (beat_index < level.directions.Count) {
            float targetBeatTime = (beat_index + 1) * beatInterval;
            beatQueue.Enqueue((level.directions[beat_index], targetBeatTime));
            beat_index++;
        }
    }
}
