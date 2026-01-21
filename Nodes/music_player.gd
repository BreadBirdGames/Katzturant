class_name MusicPlayer extends Node

signal music_tick(time: float)
signal music_start

@onready var main_player: AudioStreamPlayer = $main_player
@onready var aud_player_1: AudioStreamPlayer = $aud_player_1
@onready var aud_player_2: AudioStreamPlayer = $aud_player_2
@onready var aud_player_3: AudioStreamPlayer = $aud_player_3
@onready var aud_player_4: AudioStreamPlayer = $aud_player_4
@onready var aud_player_5: AudioStreamPlayer = $aud_player_5

func play(song: AudioStream, offset: float = 0.0):
    main_player.stream = song
    main_player.play(offset)
    music_start.emit()

func _process(_delta: float) -> void:
    if main_player.playing:
        music_tick.emit(main_player.get_playback_position() + AudioServer.get_time_since_last_mix())
    else:
        music_tick.emit(-1)
