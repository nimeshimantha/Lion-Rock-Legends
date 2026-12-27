extends Node2D

const LOCATIONS_DATA_PATH: String = "res://data/locations.json"

@export var location_id: String = "sigiriya"
@export var enemy_scene: PackedScene

var _location_data: Dictionary = {}
var _remaining_enemies: int = 0
var _completed: bool = false


func _ready() -> void:
	_location_data = _load_location_data()
	if _location_data.is_empty():
		push_warning("Missing location data for id: %s" % location_id)
		return

	GameState.set_location(location_id)
	print("%s - %s" % [_location_data.get("name", location_id), _location_data.get("intro", "")])
	_spawn_enemies()


func _load_location_data() -> Dictionary:
	if not FileAccess.file_exists(LOCATIONS_DATA_PATH):
		return {}

	var file: FileAccess = FileAccess.open(LOCATIONS_DATA_PATH, FileAccess.READ)
	if file == null:
		return {}

	var parsed: Variant = JSON.parse_string(file.get_as_text())
	file.close()

	if parsed is Dictionary and parsed.has(location_id) and parsed[location_id] is Dictionary:
		return parsed[location_id]
	return {}


func _spawn_enemies() -> void:
	if enemy_scene == null:
		push_warning("enemy_scene is not assigned on location: %s" % location_id)
		return

	var spawn_root: Node = get_node_or_null("SpawnPoints")
	if spawn_root == null:
		push_warning("SpawnPoints node not found in location: %s" % location_id)
		return

	var markers: Array[Marker2D] = []
	for child in spawn_root.get_children():
		if child is Marker2D:
			markers.append(child)

	var target_count: int = int(_location_data.get("enemy_count", 0))
	var spawn_count: int = mini(target_count, markers.size())

	for i in range(spawn_count):
		var enemy: Node2D = enemy_scene.instantiate() as Node2D
		if enemy == null:
			continue
		enemy.position = markers[i].position
		add_child(enemy)
		_remaining_enemies += 1
		enemy.tree_exited.connect(_on_enemy_exited)


func _on_enemy_exited() -> void:
	if _completed:
		return
	_remaining_enemies -= 1
	if _remaining_enemies <= 0:
		_complete_location()


func _complete_location() -> void:
	_completed = true
	var quest_id: String = "%s_clear" % location_id
	var reward: String = str(_location_data.get("reward", ""))

	GameState.complete_quest(quest_id)
	if not reward.is_empty() and not GameState.inventory.has(reward):
		GameState.inventory.append(reward)

	print("Location cleared! Reward earned: %s" % reward)
	ApiClient.save_progress(
		func(ok: bool, data: Variant) -> void:
			if ok:
				print("Progress saved.")
			else:
				push_warning("Could not save progress: %s" % str(data))
	)
