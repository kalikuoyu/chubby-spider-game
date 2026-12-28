extends CanvasLayer
class_name SpiderTouchHUD

var player: SpiderPlayer
var move_finger := -1
var look_finger := -1
var boost_finger := -1
var move_origin := Vector2.ZERO
var move_vector := Vector2.ZERO
var look_last := Vector2.ZERO
var screen_size := Vector2.ZERO
var jump_held := false

func _ready() -> void:
	process_mode = Node.PROCESS_MODE_ALWAYS
	screen_size = get_viewport().get_visible_rect().size
	queue_redraw()

func _process(_delta: float) -> void:
	if is_instance_valid(player):
		player.set_move_input(move_vector)
		queue_redraw()

func _input(event: InputEvent) -> void:
	if player == null:
		return
	if event is InputEventScreenTouch:
		if event.pressed:
			if event.position.x < screen_size.x * 0.48 and event.position.y > screen_size.y * 0.48 and move_finger == -1:
				move_finger = event.index
				move_origin = event.position
				move_vector = Vector2.ZERO
				queue_redraw()
			elif _handle_button(event.position, event.index):
				pass
			elif event.position.x >= screen_size.x * 0.48 and look_finger == -1:
				look_finger = event.index
				look_last = event.position
		else:
			if event.index == move_finger:
				move_finger = -1
				move_vector = Vector2.ZERO
				queue_redraw()
			if event.index == look_finger:
				look_finger = -1
			if event.index == boost_finger:
				boost_finger = -1
				player.boost_held = false
	elif event is InputEventScreenDrag:
		if event.index == move_finger:
			move_vector = ((event.position - move_origin) / 72.0).limit_length(1.0)
			queue_redraw()
		elif event.index == look_finger:
			player.look_drag(event.position - look_last)
			look_last = event.position

func _handle_button(pos: Vector2, finger: int) -> bool:
	var w := screen_size.x
	var h := screen_size.y
	if Rect2(w - 142, h - 142, 126, 126).has_point(pos):
		player.fire_web()
	elif Rect2(w - 280, h - 112, 112, 88).has_point(pos):
		player.jump()
	elif Rect2(w - 145, h - 270, 126, 92).has_point(pos):
		player.dodge()
	elif Rect2(w - 280, h - 220, 112, 88).has_point(pos):
		boost_finger = finger
		player.boost_held = true
	else:
		return false
	return true

func _draw() -> void:
	if screen_size == Vector2.ZERO:
		return
	var w := screen_size.x
	var h := screen_size.y
	draw_string(ThemeDB.fallback_font, Vector2(24, 34), "胖蛛侠  |  陈柄亨", HORIZONTAL_ALIGNMENT_LEFT, -1, 22, Color.WHITE)
	if is_instance_valid(player):
		draw_string(ThemeDB.fallback_font, Vector2(24, 66), "浪气值 %d%%  ·  %s" % [int(player.rage), player.status_text], HORIZONTAL_ALIGNMENT_LEFT, -1, 17, Color(1.0, 0.92, 0.82))
		draw_rect(Rect2(24, 78, 190, 9), Color(0.08, 0.08, 0.1, 0.7), true)
		draw_rect(Rect2(24, 78, 190.0 * player.rage / 100.0, 9), Color(1.0, 0.25, 0.18), true)
	var center := move_origin if move_finger != -1 else Vector2(112, h - 112)
	draw_circle(center, 66, Color(0.12, 0.16, 0.22, 0.30))
	draw_circle(center + move_vector * 42, 27, Color(0.72, 0.82, 0.95, 0.62))
	_draw_button(Vector2(w - 80, h - 82), "蛛丝")
	_draw_button(Vector2(w - 220, h - 68), "跳跃")
	_draw_button(Vector2(w - 80, h - 220), "闪避")
	_draw_button(Vector2(w - 220, h - 176), "加速")

func _draw_button(center: Vector2, label: String) -> void:
	draw_circle(center, 48, Color(0.08, 0.12, 0.2, 0.58))
	draw_arc(center, 48, 0, TAU, 48, Color(0.75, 0.88, 1.0, 0.85), 2.0)
	draw_string(ThemeDB.fallback_font, center + Vector2(-28, 6), label, HORIZONTAL_ALIGNMENT_LEFT, 70, 18, Color.WHITE)
