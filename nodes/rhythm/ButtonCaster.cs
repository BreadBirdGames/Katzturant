using Godot;

public partial class ButtonCaster : Node {
	[Signal]
	public delegate void ClickedEventHandler(Direction dir);

	public override void _Input(InputEvent @event) {
		base._Input(@event);

		if (@event.IsActionPressed("up")) {
			EmitSignal(SignalName.Clicked, (int)Direction.UP);
		} else if (@event.IsActionPressed("down")) {
			EmitSignal(SignalName.Clicked, (int)Direction.DOWN);
		} else if (@event.IsActionPressed("left")) {
			EmitSignal(SignalName.Clicked, (int)Direction.LEFT);
		} else if (@event.IsActionPressed("right")) {
			EmitSignal(SignalName.Clicked, (int)Direction.RIGHT);
		} else if (@event.IsActionPressed("dev_submit")) {
			EmitSignal(SignalName.Clicked, (int)Direction.DEVSUMBIT);
		}
	}
}
