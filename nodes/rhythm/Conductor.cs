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
    private float _game_time; // Game clock that starts before music
    private float music_start_delay; // When to start music relative to game time
    private bool music_started;
    private Level level;
    private int beat_index;

    // Lookahead system
    private Queue<(Direction dir, float beatTime, float spawnTime)> beatQueue = new Queue<(Direction, float, float)>();
    private float beatInterval; // Time between beats
    private int lookaheadBeats; // How many beats ahead to spawn
    private float lookaheadTime; // Time offset for arrow travel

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
        _game_time = 0;
        music_started = false;

        // Calculate timing
        beatInterval = 60.0f / level.bpm;
        lookaheadTime = rail.GetLookaheadTime();
        lookaheadBeats = Mathf.CeilToInt(lookaheadTime / beatInterval);

        GD.Print($"Conductor: BPM={level.bpm}, beatInterval={beatInterval}s, lookaheadTime={lookaheadTime}s, lookaheadBeats={lookaheadBeats}, firstBeat={level.firstBeatOffset}s");

        // Calculate when to start music
        float firstBeatSpawnTime = level.firstBeatOffset - lookaheadTime;
        music_start_delay = firstBeatSpawnTime < 0 ? -firstBeatSpawnTime : 0;

        GD.Print($"Music will start after {music_start_delay}s delay");

        // Pre-queue the first set of beats with natural spawn times
        for (int i = 0; i < lookaheadBeats && beat_index < level.directions.Count; i++) {
            float targetBeatTime = level.firstBeatOffset + beat_index * beatInterval;
            float spawnTime = targetBeatTime - lookaheadTime;
            beatQueue.Enqueue((level.directions[beat_index], targetBeatTime, spawnTime));
            beat_index++;
        }

        // Music will start after delay in _Process
    }

    public override void _Process(double delta) {
        base._Process(delta);

        if (level == null) return;

        // Use game clock before music starts, then switch to music time
        float currentTime = music_started ? _play_time : _game_time;

        // Advance game clock before music starts
        if (!music_started) {
            _game_time += (float)delta;

            // Start music after delay
            if (_game_time >= music_start_delay) {
                musicPlayer.Play(level.stream);
                metronome.Start(level.bpm);
                music_started = true;
                GD.Print($"Music started at game time {_game_time}s");
            }
        }

        // Spawn arrows from queue
        while (beatQueue.Count > 0) {
            var (dir, targetBeatTime, spawnTime) = beatQueue.Peek();

            // Before music starts: spawn based on game time
            // After music starts: spawn based on music time
            float adjustedSpawnTime = music_started ? spawnTime : spawnTime + music_start_delay;

            if (currentTime >= adjustedSpawnTime) {
                beatQueue.Dequeue();
                rail.AddBeat(dir, targetBeatTime);
            } else {
                break; // Not time yet
            }
        }
    }

    public void _on_music_player_tick(float time) {
        _play_time = time;
        // Arrow spawning now handled in _Process
    }

    public void _on_metronome_beat(float lastBeat) {
        // Queue the next beat when a beat occurs
        if (beat_index < level.directions.Count) {
            float targetBeatTime = level.firstBeatOffset + beat_index * beatInterval;
            float spawnTime = targetBeatTime - lookaheadTime;
            beatQueue.Enqueue((level.directions[beat_index], targetBeatTime, spawnTime));
            beat_index++;
        }
    }
}
