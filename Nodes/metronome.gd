class_name Metronome extends Node

signal beat

@export var bpm: float = 120
@export var time_signature_number: int
@export var time_signature_type: int

@export var conductor: Conductor

@export_group("Components")
@export var sound_player: AudioStreamPlayer

var beats_during_sec: float
var last_beat: int
var next_beat_pos: float

func _on_conductor_song_reset() -> void:
	beats_during_sec = 60 / bpm
	last_beat = 0
	next_beat_pos = beats_during_sec

func _process(_delta: float) -> void:
	var pos = conductor.get_music_position()

	if pos != -1 && pos >= next_beat_pos:
		# WOW WHAT BARS ARE SPIT
		last_beat = (last_beat + 1) % time_signature_number

		play_sound()
		beat.emit()

		next_beat_pos += beats_during_sec

func play_sound() -> void:
	if last_beat == 0:
		sound_player.pitch_scale = 1.5
	else:
		sound_player.pitch_scale = 1

	sound_player.play()
