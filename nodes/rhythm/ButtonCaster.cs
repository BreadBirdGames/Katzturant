using Godot;

public enum DirectionEnum {
	UP,
	DOWN,
	LEFT,
	RIGHT
}

public partial class ButtonCaster : Node {
	[Signal]
	public delegate void ClickedEventHandler(DirectionEnum dir);

	public override void _Input(InputEvent @event) {
		base._Input(@event);

		if (@event.IsActionPressed("up")) {
			EmitSignal(SignalName.Clicked, (int)DirectionEnum.UP);
		}
	}
}
