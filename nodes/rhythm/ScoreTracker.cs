using Godot;

public partial class ScoreTracker : Node {

	[Export] public int purrfectWeight;
	[Export] public int pawesomeWeight;
	[Export] public int meowWeight;
	[Export] public int catastrophicWeight;

	public int purrfectCount;
	public int pawesomeCount;
	public int meowCount;
	public int catastrophicCount;

	public int GetScore() {
		int retVal = 0;

		retVal += purrfectCount * purrfectWeight;
		retVal += pawesomeCount * pawesomeWeight;
		retVal += meowCount * meowWeight;
		retVal += catastrophicCount * catastrophicWeight;

		return retVal;
	}
}
