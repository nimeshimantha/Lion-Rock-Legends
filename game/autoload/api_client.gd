extends Node

const BASE_URL: String = "http://127.0.0.1:8000"
const PLAYER_ID_PATH: String = "user://player_id.txt"

var player_id: String = ""


func _ready() -> void:
	player_id = _load_or_create_player_id()


func _load_or_create_player_id() -> String:
	if FileAccess.file_exists(PLAYER_ID_PATH):
		var read_file: FileAccess = FileAccess.open(PLAYER_ID_PATH, FileAccess.READ)
		if read_file != null:
			var existing_id: String = read_file.get_as_text().strip_edges()
			read_file.close()
			if existing_id.length() >= 8 and existing_id.length() <= 64:
				return existing_id

	var new_id: String = _generate_device_id()
	var write_file: FileAccess = FileAccess.open(PLAYER_ID_PATH, FileAccess.WRITE)
	if write_file != null:
		write_file.store_string(new_id)
		write_file.close()
	return new_id


func _generate_device_id() -> String:
	var rng: RandomNumberGenerator = RandomNumberGenerator.new()
	rng.randomize()
	var bytes: PackedByteArray = PackedByteArray()
	for i in range(16):
		bytes.append(rng.randi_range(0, 255))
	return bytes.hex_encode()


func _request(method: int, path: String, body: Variant, callback: Callable) -> void:
	var http: HTTPRequest = HTTPRequest.new()
	add_child(http)

	http.request_completed.connect(
		func(result: int, response_code: int, _headers: PackedStringArray, raw_body: PackedByteArray) -> void:
			var text: String = raw_body.get_string_from_utf8()
			var parsed: Variant = null
			if not text.is_empty():
				parsed = JSON.parse_string(text)
			var ok: bool = result == HTTPRequest.RESULT_SUCCESS and response_code >= 200 and response_code < 300
			if callback.is_valid():
				callback.call(ok, parsed if parsed != null else text)
			http.queue_free()
	)

	var headers: PackedStringArray = PackedStringArray([
		"Content-Type: application/json",
		"X-Player-Id: %s" % player_id,
	])
	var payload: String = ""
	if body != null:
		payload = JSON.stringify(body)

	var err: Error = http.request(BASE_URL + path, headers, method, payload)
	if err != OK:
		if callback.is_valid():
			callback.call(false, {"error": "request_failed", "code": err})
		http.queue_free()


func save_progress(callback: Callable = Callable()) -> void:
	_request(HTTPClient.METHOD_POST, "/progress", GameState.to_dict(), callback)


func load_progress(callback: Callable = Callable()) -> void:
	_request(HTTPClient.METHOD_GET, "/progress", null, callback)


func submit_score(score: int, callback: Callable = Callable()) -> void:
	_request(HTTPClient.METHOD_POST, "/scores", {"score": score}, callback)
