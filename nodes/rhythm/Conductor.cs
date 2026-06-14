using System.Transactions;
using Godot;

// The one who takes care of state and intercommunication in the rhythm system
public partial class Conductor : Node {
    private Direction _clickDir;
    private float _clickTime;

    // Pending click state — stored on click, evaluated on beat
    private bool _hasClick;

    private float _play_time;
    private int beat_index;
    private Level level;
    public bool playing;
    public bool started;

    [Export] public float purrfect = 0.1f;
    [Export] public float pawesome = 0.25f;
    [Export] public float meow = 0.5f;

    [Export] public Metronome metronome;

    [ExportGroup("Internal")]
    [Export] public AnimationPlayer gamePlayer;
    [Export] public MusicPlayer musicPlayer;
    [Export] public Rail rail;
    [Export] public ResultsPanel resultsPanel;
    [Export] public ScoreTracker scoreTracker;
    [Export] public Timer startTimer;

    public override void _Ready() {
        base._Ready();
        Debug.Assert(musicPlayer != null, "Conductor has no MusicPlayer");
    }

    public float GetSPB() {
        return 60 / level.bpm;
    }

    public float GetMusicPos() {
        return started ? _play_time : -1;
    }

    public void StartSong(Level level) {
        this.level = level;
        GD.Print("Waiting with level start");

        var offsetDuration = level.firstBeatOffset * (60 / level.bpm);
        rail.Start(level.directions, offsetDuration);
        musicPlayer.LoadSong(level.stream);
        playing = true;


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
        playing = false;
    }

    private void _startSong() {
        GD.Print("Starting level...");
        started = true;

        musicPlayer.Play();
        metronome.Start(level.bpm);
    }

    public void _on_button_caster_clicked(Direction dir) {
        rail.Slice();

        _hasClick = true;
        _clickDir = dir;
        _clickTime = _play_time;
    }

    public void _on_start_timer_timeout() {
        _startSong();
    }

    public void _on_music_player_tick(float time) {
        _play_time = time;
    }

    public void _on_game_player_animation_finished(string anim_name) {
        if (anim_name == "win_anim") {
            resultsPanel.Win();
        }
    }

    public void _on_metronome_beat(float lastBeat) {
        // Evaluate the current beat before advancing
        if (beat_index < level.directions.Count) {
            _evaluateBeat(beat_index);
        }

        beat_index++;

        if (beat_index >= level.directions.Count) {
            StopGame();
            gamePlayer.Play("win_anim");
        }
    }

    private void _evaluateBeat(int beatIdx) {
        var expectedDir = level.directions[beatIdx];

        if (expectedDir == Direction.NONE) return;

        // No click at all — miss
        if (!_hasClick) {
            scoreTracker.catastrophicCount++;
            GD.Print("CATASTROPHIC (miss)");
            return;
        }

        _hasClick = false;

        // Wrong direction
        if (_clickDir != expectedDir && _clickDir != Direction.DEVSUMBIT) {
            scoreTracker.catastrophicCount++;
            GD.Print("CATASTROPHIC (wrong direction)");
            return;
        }

        // Check timing against the closest beat
        var maybeHit = metronome.GetClosestBeatHit(_clickTime);
        if (maybeHit is not BeatHit hit) {
            scoreTracker.catastrophicCount++;
            return;
        }

        GD.Print(hit.Dist);

        if (hit.Dist <= purrfect) {
            scoreTracker.purrfectCount++;
            GD.Print("Purrfect");
        } else if (hit.Dist <= pawesome) {
            scoreTracker.pawesomeCount++;
            GD.Print("Pawesome");
        } else if (hit.Dist <= meow) {
            scoreTracker.meowCount++;
            GD.Print("Meow");
        } else {
            // Clicked but timing was too far off
            scoreTracker.catastrophicCount++;
            GD.Print("CATASTROPHIC (bad timing)");
        }
    }
}