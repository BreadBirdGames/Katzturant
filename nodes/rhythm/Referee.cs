using Godot;

// The one who takes care of state and intercommunication in the rhythm system
public partial class Referee : Node {
    private static Referee instance = null; // Singleton pattern but avoiding godot's "autoloads always exist" ideas...
    public static Referee Getinstance() { GD.Print(instance); return instance; }
    public static void Setinstance(Referee newReferee) { instance = newReferee; }
    public override void _Ready() {
        if (Getinstance() == null) {
            Setinstance(this);
        } else {
            QueueFree(); // We only want one referee at a time
        }

        base._Ready();
    }
    // Actual code below

    private float _play_time;

    public float GetMusicPos() {
        return _play_time;
    }
}
