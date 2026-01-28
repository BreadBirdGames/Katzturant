using Godot;
using System;

public partial class Judge : Node {
	[Signal]
	public delegate void FailureEventHandler();
	[Signal]
	public delegate void SucessEventHandler();
}
