extends CharacterBody2D

@export var max_hp: int = 40
@export var speed: float = 90.0
@export var damage_to_player: int = 8
@export var attack_interval: float = 1.0

var hp: int = 0
var _attack_timer: float = 0.0
var _contact_distance: float = 28.0


func _ready() -> void:
	hp = max_hp
	add_to_group("enemies")


func _physics_process(delta: float) -> void:
	var player: Node2D = get_tree().get_first_node_in_group("player") as Node2D
	if player == null:
		return

	var to_player: Vector2 = player.global_position - global_position
	var distance: float = to_player.length()

	if distance > _contact_distance:
		velocity = to_player.normalized() * speed
		move_and_slide()
	else:
		velocity = Vector2.ZERO

	_attack_timer = maxf(_attack_timer - delta, 0.0)
	if distance <= _contact_distance and _attack_timer <= 0.0:
		GameState.damage(damage_to_player)
		_attack_timer = attack_interval


func take_hit(amount: int) -> void:
	if amount <= 0:
		return
	hp -= amount
	if hp <= 0:
		queue_free()
