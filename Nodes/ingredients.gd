class_name IngredientsList extends HBoxContainer

@export var ingredients: Array[Ingredient] = []
#@export var item_prefab: IngredientItem

func _ready() -> void:
	for ingredient: Ingredient in ingredients:
		var item = IngredientItem.new()
		item.icon = ingredient.icon
		add_child(item)
