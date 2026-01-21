class_name ButtonCaster extends Node

enum Direction {
    UP,
    DOWN,
    LEFT,
    RIGHT
}

signal button_clicked(dir: Direction)

func _input(event):
    if event.is_action_pressed("up"):
        button_clicked.emit(Direction.UP)
    elif event.is_action_pressed("down"):
        button_clicked.emit(Direction.DOWN)
    elif event.is_action_pressed("left"):
        button_clicked.emit(Direction.LEFT)
    elif event.is_action_pressed("right"):
        button_clicked.emit(Direction.RIGHT)
