extends Node

signal health_changed(value: int)
signal location_changed(location_id: String)
signal quest_completed(quest_id: String)

const MAX_HEALTH: int = 100

var player_name: String = "Traveler"
var health: int = MAX_HEALTH
var current_location: String = "sigiriya"
var completed_quests: Array[String] = []
var inventory: Array[String] = []


func damage(amount: int) -> void:
	if amount <= 0:
		return
	health = clampi(health - amount, 0, MAX_HEALTH)
	health_changed.emit(health)


func heal(amount: int) -> void:
	if amount <= 0:
		return
	health = clampi(health + amount, 0, MAX_HEALTH)
	health_changed.emit(health)


func set_location(location_id: String) -> void:
	if current_location == location_id:
		return
	current_location = location_id
	location_changed.emit(current_location)


func complete_quest(quest_id: String) -> void:
	if quest_id.is_empty() or completed_quests.has(quest_id):
		return
	completed_quests.append(quest_id)
	quest_completed.emit(quest_id)


func to_dict() -> Dictionary:
	return {
		"player_name": player_name,
		"health": health,
		"current_location": current_location,
		"completed_quests": completed_quests.duplicate(),
		"inventory": inventory.duplicate(),
	}


func load_from_dict(data: Dictionary) -> void:
	if data.has("player_name"):
		player_name = str(data["player_name"])
	if data.has("health"):
		health = clampi(int(data["health"]), 0, MAX_HEALTH)
		health_changed.emit(health)
	if data.has("current_location"):
		current_location = str(data["current_location"])
		location_changed.emit(current_location)
	if data.has("completed_quests") and data["completed_quests"] is Array:
		completed_quests.clear()
		for quest_id in data["completed_quests"]:
			completed_quests.append(str(quest_id))
	if data.has("inventory") and data["inventory"] is Array:
		inventory.clear()
		for item in data["inventory"]:
			inventory.append(str(item))
