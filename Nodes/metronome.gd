class_name Metronome extends Node

signal beat

@export var bpm: float = 120
@export var time_signature_number: int
@export var time_signature_type: int

@export var conductor: Conductor

@export_group("Components")
@export var sound_player: AudioStreamPlayer

var signature_counter: int = 0

var beats_during_sec: float
var last_beat: int
var next_beat_pos: float

func _on_conductor_song_reset() -> void:
	beats_during_sec = 60 / bpm
	last_beat = 0
	next_beat_pos = beats_during_sec

func _process(_delta: float) -> void:
	var pos = conductor.get_music_position()
	print(pos, next_beat_pos)

	if pos != -1 && pos >= next_beat_pos:
		last_beat += 1

		play_sound()
		beat.emit()

		next_beat_pos += beats_during_sec

func play_sound() -> void:
	signature_counter += 1
	if signature_counter == time_signature_number:
		sound_player.pitch_scale = 1.5
		signature_counter = 0
	else:
		sound_player.pitch_scale = 1
	
	sound_player.play()
