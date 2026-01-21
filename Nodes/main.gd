extends Node

@export var song: AudioStream
@export var offset: float
@export var player: MusicPlayer

func _ready() -> void:
	player.play(song, offset)
