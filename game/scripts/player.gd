extends CharacterBody2D

const SPEED: float = 180.0
const ATTACK_RANGE: float = 56.0
const ATTACK_DAMAGE: int = 25

@export var attack_cooldown: float = 0.4

var _cooldown_remaining: float = 0.0


func _ready() -> void:
	add_to_group("player")


func _physics_process(delta: float) -> void:
	var direction: Vector2 = Input.get_vector("move_left", "move_right", "move_up", "move_down")
	velocity = direction * SPEED
	move_and_slide()

	if _cooldown_remaining > 0.0:
		_cooldown_remaining = maxf(_cooldown_remaining - delta, 0.0)

	if Input.is_action_just_pressed("attack") and _cooldown_remaining <= 0.0:
		_perform_attack()
		_cooldown_remaining = attack_cooldown


func _perform_attack() -> void:
	for node in get_tree().get_nodes_in_group("enemies"):
		if node is Node2D and node.has_method("take_hit"):
			var distance: float = global_position.distance_to(node.global_position)
			if distance <= ATTACK_RANGE:
				node.take_hit(ATTACK_DAMAGE)
