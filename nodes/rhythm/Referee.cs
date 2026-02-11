using Godot;

// The one who takes care of state and intercommunication in the rhythm system
public partial class Referee : Node {
    [Export] public MusicPlayer musicPlayer;
    [Export] public Metronome metronome;

    private float _play_time;

    public float GetMusicPos() {
        return _play_time;
    }

    public void StartSong(AudioStream stream, Direction[] directions) {
        musicPlayer.Play(stream);
        metronome.Start((float)stream._GetBpm());
    }
}
