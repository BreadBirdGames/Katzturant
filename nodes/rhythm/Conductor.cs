using Godot;

// The one who takes care of state and intercommunication in the rhythm system
public partial class Conductor : Node {
    // Replace later based on settings
    private const float PURRFECT = 0.15f;
    private const float PAWESOME = 0.25f;
    private const float MEOW = 0.35f;
    private const float CATASTROPHIC = 0.45f;

    [ExportGroup("Internal")]
    [Export] public MusicPlayer musicPlayer;
    [Export] public Timer startTimer;
    [Export] public Metronome metronome;
    [Export] public ScoreTracker scoreTracker;
    [Export] public Rail rail;
    [Export] public ResultsPanel resultsPanel;

    private float _play_time;
    private Level level;
    private int beat_index;

    public override void _Ready() {
        base._Ready();
        Debug.Assert(musicPlayer != null, "Conductor has no MusicPlayer");
    }

    public float GetSPB() {
        return 60 / level.bpm;
    }

    public float GetMusicPos() {
        return _play_time;
    }

    public void StartSong(Level level) {
        this.level = level;
        GD.Print("Waiting with level start");

        float offsetDuration = level.firstBeatOffset * (60 / level.bpm);
        rail.Start(level.directions, offsetDuration);

        if (level.firstBeatOffset != 0) {
            startTimer.WaitTime = offsetDuration;
            startTimer.Start();
        } else {
            _startSong();
        }
    }

    public void StopGame() {
        musicPlayer.Stop();
        metronome.Stop();
        rail.Stop();
    }

    private void _startSong() {
        GD.Print("Starting level...");

        musicPlayer.Play(level.stream);
        metronome.Start(level.bpm);
    }

    public void _on_button_caster_clicked(Direction dir) {
        // Play our slice animation
        rail.Slice();

        BeatHit? maybeHit = metronome.GetClosestBeatHit(_play_time);
        if (maybeHit is not BeatHit hit) {
            return;
        }

        // Check if this beat is within the level's direction list
        if (hit.Beat < 0 || hit.Beat >= level.directions.Count) {
            return;
        }

        Direction hit_dir = level.directions[hit.Beat];

        if (dir == hit_dir || dir == Direction.DEVSUMBIT) {
            GD.Print(hit.Dist);

            if (hit.Dist <= PURRFECT) {
                scoreTracker.purrfectCount++;
                GD.Print("Purfect");
            } else if (hit.Dist <= PAWESOME) {
                scoreTracker.pawesomeCount++;
                GD.Print("Pawesome");
            } else if (hit.Dist <= MEOW) {
                scoreTracker.meowCount++;
                GD.Print("MEOW");
            } else if (hit.Dist <= CATASTROPHIC) {
                scoreTracker.catastrophicCount++;
                GD.Print("CATASTROPHIC");
            }
        }
    }

    public void _on_start_timer_timeout() {
        _startSong();
    }

    public void _on_music_player_tick(float time) {
        _play_time = time;
    }

    public void _on_metronome_beat(float lastBeat) {
        beat_index++;
        if (beat_index >= level.directions.Count) {
            resultsPanel.Win();
        }
    }
}