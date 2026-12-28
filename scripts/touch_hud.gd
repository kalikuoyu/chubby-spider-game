extends Control
class_name SpiderTouchHUD

var player: SpiderPlayer
var move_finger := -1
var look_finger := -1
var boost_finger := -1
var move_origin := Vector2.ZERO
var move_vector := Vector2.ZERO
var look_last := Vector2.ZERO
var screen_size := Vector2.ZERO
var game_started := false
var sensitivity_step := 0.0005
var pressed_action := ""
var action_finger := -1
var _touch_roles: Dictionary = {}

func _ready() -> void:
	process_mode = Node.PROCESS_MODE_ALWAYS
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	_refresh_screen_size()
	set_process_input(true)
	get_tree().paused = true
	queue_redraw()

func _refresh_screen_size() -> void:
	# InputEventScreenTouch positions and Control drawing coordinates are both
	# expressed in viewport coordinates. Refresh after orientation/resolution changes.
	screen_size = get_viewport_rect().size

func _notification(what: int) -> void:
	if what == NOTIFICATION_RESIZED or what == NOTIFICATION_WM_SIZE_CHANGED:
		_refresh_screen_size()
		queue_redraw()

func _process(_delta: float) -> void:
	_refresh_screen_size()
	if is_instance_valid(player):
		player.set_move_input(move_vector)
	queue_redraw()

func _input(event: InputEvent) -> void:
	if event is InputEventScreenTouch:
		_refresh_screen_size()
		if event.pressed:
			_handle_touch_begin(event.index, event.position)
		else:
			_handle_touch_end(event.index)
	elif event is InputEventScreenDrag:
		_handle_touch_drag(event.index, event.position)

func _handle_touch_begin(finger: int, pos: Vector2) -> void:
	if player == null:
		return
	if _touch_roles.has(finger):
		return
	if not game_started:
		# The title screen is a full-screen start target. This avoids tiny or
		# offset start hitboxes on phones with different aspect ratios.
		game_started = true
		get_tree().paused = false
		queue_redraw()
		return
	if get_tree().paused:
		_handle_pause_touch(pos)
		_touch_roles[finger] = "menu"
		return
	if pos.x >= screen_size.x - 112.0 and pos.y <= 92.0:
		_open_pause_menu()
		_touch_roles[finger] = "pause"
		return
	var action := _get_action_at(pos)
	if not action.is_empty():
		_touch_roles[finger] = action
		action_finger = finger
		pressed_action = action
		_perform_action_press(action, finger)
		queue_redraw()
		return
	# Movement owns only the lower-left quadrant. It never becomes a camera drag.
	if pos.x < screen_size.x * 0.46 and pos.y > screen_size.y * 0.48 and move_finger == -1:
		move_finger = finger
		_touch_roles[finger] = "move"
		move_origin = pos
		move_vector = Vector2.ZERO
		queue_redraw()
		return
	# Camera look owns the remaining right-side surface, excluding all buttons.
	if pos.x >= screen_size.x * 0.46 and look_finger == -1:
		look_finger = finger
		_touch_roles[finger] = "look"
		look_last = pos

func _handle_touch_drag(finger: int, pos: Vector2) -> void:
	if not _touch_roles.has(finger) or player == null:
		return
	match String(_touch_roles[finger]):
		"move":
			move_vector = ((pos - move_origin) / 78.0).limit_length(1.0)
		"look":
			player.look_drag(pos - look_last)
			look_last = pos
		_:
			pass

func _handle_touch_end(finger: int) -> void:
	if not _touch_roles.has(finger):
		return
	var role := String(_touch_roles[finger])
	_touch_roles.erase(finger)
	if role == "move":
		move_finger = -1
		move_vector = Vector2.ZERO
	elif role == "look":
		look_finger = -1
	elif role == "boost":
		boost_finger = -1
		if is_instance_valid(player):
			player.boost_held = false
	if action_finger == finger:
		action_finger = -1
		pressed_action = ""
	queue_redraw()

func _get_action_at(pos: Vector2) -> String:
	var w := screen_size.x
	var h := screen_size.y
	if Rect2(w - 142, h - 142, 126, 126).has_point(pos):
		return "web"
	if Rect2(w - 280, h - 112, 112, 88).has_point(pos):
		return "jump"
	if Rect2(w - 145, h - 270, 126, 92).has_point(pos):
		return "dodge"
	if Rect2(w - 280, h - 220, 112, 88).has_point(pos):
		return "boost"
	return ""

func _perform_action_press(action: String, finger: int) -> void:
	match action:
		"web":
			player.fire_web()
		"jump":
			player.jump()
		"dodge":
			player.dodge()
		"boost":
			boost_finger = finger
			player.boost_held = true

func _open_pause_menu() -> void:
	move_vector = Vector2.ZERO
	player.boost_held = false
	get_tree().paused = true
	queue_redraw()

func _handle_pause_touch(pos: Vector2) -> void:
	var center := screen_size * 0.5
	if Rect2(center.x - 135, center.y - 10, 270, 76).has_point(pos):
		get_tree().paused = false
	elif Rect2(center.x - 135, center.y + 92, 76, 68).has_point(pos):
		player.look_sensitivity = maxf(0.001, player.look_sensitivity - sensitivity_step)
	elif Rect2(center.x + 59, center.y + 92, 76, 68).has_point(pos):
		player.look_sensitivity = minf(0.008, player.look_sensitivity + sensitivity_step)
	queue_redraw()

func _draw() -> void:
	if screen_size == Vector2.ZERO:
		return
	var w := screen_size.x
	var h := screen_size.y
	if not game_started:
		_draw_main_menu(w, h)
		return
	if get_tree().paused:
		_draw_pause_menu(w, h)
		return
	draw_string(ThemeDB.fallback_font, Vector2(24, 34), "胖蛛侠  |  陈柄亨", HORIZONTAL_ALIGNMENT_LEFT, -1, 22, Color.WHITE)
	if is_instance_valid(player):
		draw_string(ThemeDB.fallback_font, Vector2(24, 66), "浪气值 %d%%  ·  %s" % [int(player.rage), player.status_text], HORIZONTAL_ALIGNMENT_LEFT, -1, 17, Color(1.0, 0.92, 0.82))
		draw_rect(Rect2(24, 78, 190, 9), Color(0.08, 0.08, 0.1, 0.7), true)
		draw_rect(Rect2(24, 78, 190.0 * player.rage / 100.0, 9), Color(1.0, 0.25, 0.18), true)
	var center := move_origin if move_finger != -1 else Vector2(112, h - 112)
	draw_circle(center, 66, Color(0.12, 0.16, 0.22, 0.30))
	draw_circle(center + move_vector * 42, 27, Color(0.72, 0.82, 0.95, 0.62))
	_draw_button(Vector2(w - 80, h - 82), "蛛丝", pressed_action == "web")
	_draw_button(Vector2(w - 220, h - 68), "跳跃", pressed_action == "jump")
	_draw_button(Vector2(w - 80, h - 220), "闪避", pressed_action == "dodge")
	_draw_button(Vector2(w - 220, h - 176), "加速", pressed_action == "boost")
	draw_circle(Vector2(w - 64, 54), 34, Color(0.08, 0.12, 0.2, 0.65))
	draw_string(ThemeDB.fallback_font, Vector2(w - 82, 61), "暂停", HORIZONTAL_ALIGNMENT_LEFT, 40, 17, Color.WHITE)

func _draw_main_menu(w: float, h: float) -> void:
	draw_rect(Rect2(Vector2.ZERO, Vector2(w, h)), Color(0.015, 0.025, 0.05, 0.94), true)
	draw_string(ThemeDB.fallback_font, Vector2(0, h * 0.34), "胖蛛侠", HORIZONTAL_ALIGNMENT_CENTER, w, 64, Color(0.95, 0.20, 0.20))
	draw_string(ThemeDB.fallback_font, Vector2(0, h * 0.43), "陈柄亨 · CXY终结者", HORIZONTAL_ALIGNMENT_CENTER, w, 25, Color(0.88, 0.92, 1.0))
	draw_rect(Rect2(w * 0.5 - 145, h * 0.62, 290, 90), Color(0.65, 0.10, 0.15, 0.95), true)
	draw_string(ThemeDB.fallback_font, Vector2(0, h * 0.62 + 57), "点击屏幕开始游戏", HORIZONTAL_ALIGNMENT_CENTER, w, 30, Color.WHITE)
	draw_string(ThemeDB.fallback_font, Vector2(0, h * 0.86), "左侧移动 · 右侧转动视角 · 右下角使用技能", HORIZONTAL_ALIGNMENT_CENTER, w, 17, Color(0.72, 0.78, 0.88))

func _draw_pause_menu(w: float, h: float) -> void:
	draw_rect(Rect2(Vector2.ZERO, Vector2(w, h)), Color(0.01, 0.02, 0.04, 0.78), true)
	var center := screen_size * 0.5
	draw_rect(Rect2(center.x - 190, center.y - 180, 380, 360), Color(0.08, 0.11, 0.17, 0.98), true)
	draw_string(ThemeDB.fallback_font, Vector2(0, center.y - 112), "游戏暂停", HORIZONTAL_ALIGNMENT_CENTER, w, 34, Color.WHITE)
	draw_rect(Rect2(center.x - 135, center.y - 10, 270, 76), Color(0.65, 0.10, 0.15, 0.95), true)
	draw_string(ThemeDB.fallback_font, Vector2(0, center.y + 37), "继续游戏", HORIZONTAL_ALIGNMENT_CENTER, w, 25, Color.WHITE)
	draw_string(ThemeDB.fallback_font, Vector2(0, center.y + 91), "视角灵敏度", HORIZONTAL_ALIGNMENT_CENTER, w, 19, Color(0.85, 0.9, 1.0))
	draw_rect(Rect2(center.x - 135, center.y + 112, 76, 58), Color(0.18, 0.25, 0.36), true)
	draw_rect(Rect2(center.x + 59, center.y + 112, 76, 58), Color(0.18, 0.25, 0.36), true)
	draw_string(ThemeDB.fallback_font, Vector2(center.x - 109, center.y + 151), "−", HORIZONTAL_ALIGNMENT_LEFT, 40, 30, Color.WHITE)
	draw_string(ThemeDB.fallback_font, Vector2(center.x + 85, center.y + 151), "+", HORIZONTAL_ALIGNMENT_LEFT, 40, 30, Color.WHITE)
	draw_string(ThemeDB.fallback_font, Vector2(0, center.y + 211), "触摸左右两侧调整灵敏度", HORIZONTAL_ALIGNMENT_CENTER, w, 16, Color(0.68, 0.74, 0.84))

func _draw_button(center: Vector2, label: String, active := false) -> void:
	var fill := Color(0.65, 0.12, 0.16, 0.82) if active else Color(0.08, 0.12, 0.2, 0.58)
	draw_circle(center, 48, fill)
	draw_arc(center, 48, 0, TAU, 48, Color(0.75, 0.88, 1.0, 0.85), 2.0)
	draw_string(ThemeDB.fallback_font, center + Vector2(-28, 6), label, HORIZONTAL_ALIGNMENT_LEFT, 70, 18, Color.WHITE)
