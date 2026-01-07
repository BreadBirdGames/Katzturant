class_name Metronome extends Node

signal beat

var _bpm: float = 120
@export var bpm: float:
	get:
		return _bpm
	set(value):
		if clock_timer:
			clock_timer.wait_time = 60 / value

		_bpm = value

var signature_counter: int = 0
@export var time_signature_number: int
@export var time_signature_type: int

@export_group("Components")
@export var clock_timer: Timer
@export var sound_player: AudioStreamPlayer


func _ready() -> void:
	clock_timer.wait_time = 60 / bpm
	clock_timer.start()

func _on_timer_timeout() -> void:
	signature_counter += 1
	if signature_counter == time_signature_number:
		sound_player.pitch_scale = 1.5
		signature_counter = 0
	else:
		sound_player.pitch_scale = 1
	
	print("Beat")
	sound_player.play()
	beat.emit()
