using Godot;

// The one who takes care of state and intercommunication in the rhythm system
public partial class Referee : Node {
    [ExportGroup("Internal")]
    [Export] public MusicPlayer musicPlayer;
    [Export] public Metronome metronome;

    private float _play_time;

    public override void _Ready() {
        base._Ready();
        Debug.Assert(musicPlayer != null, "MusicPlayer is null");
    }

    public float GetMusicPos() {
        return _play_time;
    }

    public void StartSong(Level level) {
        musicPlayer.Play(level.stream);
        metronome.Start(level.bpm);
    }

    public void _on_music_player_tick(float time) {
        _play_time = time;
    }
}
