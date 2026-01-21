extends Node

func _on_button_clicked(dir: ButtonCaster.Direction) -> void:
	print(dir)

func _on_music_player_music_tick(time: float) -> void:
	print(time)
