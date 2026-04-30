using System.Reflection;
using Godot;

public class Score {
	public string levelUID;
	public int purrfect;
	public int pawesome;
	public int meow;
	public int catastrophic;
	public int score;
}

public partial class ScoreManager : Node {
	public static ScoreManager Instance;

	private const string LEVELS_PATH = "res://resources/levels";
	private const string SCORES_PATH = "user://scores.dat";

	Godot.Collections.Array<string> levelUIDS = new Godot.Collections.Array<string>();
	Score[] scores;

	public override void _Ready() {
		Instance = this;

		Godot.Collections.Array<Level> levels = new Godot.Collections.Array<Level>();
		GetLevels(ref levels); // Pass levels by ref to get them all
		GD.Print(levels);

		for (int i = 0; i < levels.Count; i++) {
			Level level = levels[i];
			string uid = ResourceUid.PathToUid(level.ResourcePath);

			Debug.Assert(level.ResourcePath != uid, "Level does not have UID");

			levelUIDS.Add(uid);
		}
		GD.Print(levelUIDS);

		scores = new Score[levels.Count]; // We want as many scores as levels
		Godot.Collections.Dictionary<string, Godot.Collections.Dictionary> rawScores = GetRawScores();
		GD.Print(scores, ": ", scores.Length);

		if (rawScores != null) {
			foreach (var (key, value) in rawScores) { // Key is Level UID
				for (int i = 0; i < levelUIDS.Count; i++) {
					string uid = levelUIDS[i];

					if (key == uid) { // IT*S OUT LEVEL!
						scores[i] = new Score();
						//scores[i].levelUID = uid;
						GetScore(ref scores[i], value);
					}
				}
			}
		}

		GD.Print(scores, ": ", scores.Length);
	}

	private void GetScore(ref Score score, Godot.Collections.Dictionary dict) {
		if (dict == null)
			return;

		var type = typeof(Score);

		foreach (var prop in type.GetFields(BindingFlags.Public | BindingFlags.Instance)) {
			if (!dict.ContainsKey(prop.Name))
				continue;

			var value = dict[prop.Name];

			try {
				// Convert value safely to the field type
				if (prop.FieldType == typeof(int))
					prop.SetValue(score, (int)value);
				else if (prop.FieldType == typeof(string))
					prop.SetValue(score, value.AsString());
				else
					prop.SetValue(score, value);
			} catch {
				GD.PrintErr($"Failed to assign {prop.Name}");
			}
		}
	}

	private Godot.Collections.Dictionary ScoreToDict(Score score) {
		var dict = new Godot.Collections.Dictionary();
		var type = typeof(Score);

		foreach (var prop in type.GetFields(BindingFlags.Public | BindingFlags.Instance)) {
			var value = prop.GetValue(score);
			if (prop.FieldType == typeof(int))
				dict[prop.Name] = (int)value;
			else if (prop.FieldType == typeof(string))
				dict[prop.Name] = (string)value;
		}

		return dict;
	}

	private string ScoresToJson(Score[] scores) {
		var dict = new Godot.Collections.Dictionary();

		for (int i = 0; i < scores.Length; i++) {
			if (scores[i] == null)
				continue;

			string uid = levelUIDS[i];
			dict[uid] = ScoreToDict(scores[i]);
		}

		return Json.Stringify(dict);
	}

	public void SetScore(Score score) {
		SetScore(score, true);
	}

	public void SetScore(Score score, bool save) {
		GD.Print(score.levelUID);
		GD.Print(levelUIDS);
		GD.Print(scores);

		if (OS.GetName() == "Web") return;

		int index = levelUIDS.IndexOf(score.levelUID);
		Debug.Assert(index >= 0 && index < scores.Length, "Invalid score");
		scores[index] = score;

		if (save) {
			Save();
		}
	}

	private void Save() {
		var json = ScoresToJson(scores);
		using var file = FileAccess.Open(SCORES_PATH, FileAccess.ModeFlags.Write);

		file.StoreString(json);
	}

	private Godot.Collections.Dictionary<string, Godot.Collections.Dictionary> GetRawScores() {
		using var file = FileAccess.Open(SCORES_PATH, FileAccess.ModeFlags.Read);
		if (file != null) {
			string content = file.GetAsText();
			var json = Json.ParseString(content);
			return json.AsGodotDictionary<string, Godot.Collections.Dictionary>();
		} else {
			GD.Print("No Scores file, continuing");
			return null;
		}
	}

	private void GetLevels(ref Godot.Collections.Array<Level> levels) {
		using var dir = DirAccess.Open(LEVELS_PATH);

		if (dir != null) {
			dir.ListDirBegin();
			string fileName = dir.GetNext();
			while (fileName != "") {
				if (fileName.GetExtension() == "tres") {
					string filePath = LEVELS_PATH + "/" + fileName;

					if (dir.CurrentIsDir()) {
						GetLevels(ref levels);
					} else {
						Level level = ResourceLoader.Load(filePath) as Level;
						if (level != null) {
							levels.Add(level);
						}
					}
				}

				fileName = dir.GetNext();
			}
		} else {
			// Trigger assertion failure
			Debug.Assert(false, "LEVELS_PATH is invalid dir");
		}
	}
}
