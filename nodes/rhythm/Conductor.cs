using Godot;

// The one who takes care of state and intercommunication in the rhythm system
public partial class Conductor : Node {
    [ExportGroup("Internal")]
    [Export] public MusicPlayer musicPlayer;
    [Export] public Metronome metronome;
    [Export] public Rail rail;

    private float _play_time;
    private Level level;
    private int beat_index;

    public override void _Ready() {
        base._Ready();
        Debug.Assert(musicPlayer != null, "Conductor has no MusicPlayer");
    }

    public float GetMusicPos() {
        return _play_time;
    }

    public void StartSong(Level level) {
        this.level = level;

        musicPlayer.Play(level.stream);
        metronome.Start(level.bpm);
    }

    public void _on_music_player_tick(float time) {
        _play_time = time;
    }

    public void _on_metronome_beat(float lastBeat) {

        // Replace with end screen later...
        Debug.Assert(level.directions.Count != beat_index, "Reached end");

        rail.AddBeat(level.directions[beat_index]);
        beat_index++;
    }
}
