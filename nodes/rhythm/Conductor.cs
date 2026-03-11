using Godot;

// The one who takes care of state and intercommunication in the rhythm system
public partial class Conductor : Node {
    // Replace later based on settings
    private const float PURRFECT = 0.15f;
    private const float PAWESOME = 0.25f;
    //private const float MEOW = ;
    //private const float CATASTROPHIC = ;

    [ExportGroup("Internal")]
    [Export] public MusicPlayer musicPlayer;
    [Export] public Timer startTimer;
    [Export] public Metronome metronome;
    [Export] public Rail rail;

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

        if (dir == hit_dir) {
            GD.Print(hit.Dist);

            if (hit.Dist <= PURRFECT) {
                GD.Print("Purfect");
            } else if (hit.Dist <= PAWESOME) {
                GD.Print("Pawesome");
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
            // Replace with end screen later...
            GD.Print("Reached end");
        }
    }
}