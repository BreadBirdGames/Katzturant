class_name IngredientItem extends Control

@export var icon: Texture2D
@export var texture_rect: TextureRect

func _ready() -> void:
	texture_rect.texture = icon
