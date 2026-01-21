class_name Conductor extends Node

signal song_reset

var music_pos: float

func _on_button_clicked(dir: ButtonCaster.Direction) -> void:
	print(dir)

func _on_music_player_music_start() -> void:
	song_reset.emit()

func _on_music_player_music_tick(time: float) -> void:
	music_pos = time

func get_music_position() -> float:
	return music_pos
