class_name IngredientsList extends HBoxContainer

@export var ingredients: Array[Ingredient] = []
@export var item_prefab: PackedScene

func _ready() -> void:
	for ingredient: Ingredient in ingredients:
		var item = item_prefab.instantiate()
		item.icon = ingredient.icon
		add_child(item)
