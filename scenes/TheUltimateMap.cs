using Godot;
using System;

public partial class TheUltimateMap : Control {
	[Export(PropertyHint.File, "*.tscn,")] public string loadPath;
	[Export] public Level lvl_1;
	[Export] public Level lvl_2;
	[Export] public Level lvl_3;
	[Export] public Level lvl_4;
	[Export] public Level lvl_5;
	[Export] public Level lvl_6;
	[Export] public Level lvl_7;

	public void _on_lvl_1_pressed() {
		GD.Print("CARS");
		//LoadingScreen.Instance.LoadScene(loadPath, [level]);
	}
	public void _on_lvl_2_pressed() {
		GD.Print("CARS 2!?");
	}
	public void _on_lvl_3_pressed() {
		GD.Print("Absolute Cars 3 *hands in the air*");
	}
	public void _on_lvl_4_pressed() {
		GD.Print("PLEEEAAASE CARS 4 I BEG HOLY SHIIIIIIIITTTTTTTTTTT!!!!");
	}
	public void _on_lvl_5_pressed() {
		GD.Print("This has to be the shorts right? If im lyin im cryin");
	}
	public void _on_lvl_6_pressed() {
		GD.Print("Planes? Perhaps?");
	}
	public void _on_lvl_7_pressed() {
		GD.Print("I can only dream, beg and cry for a cars 5");
	}
}

