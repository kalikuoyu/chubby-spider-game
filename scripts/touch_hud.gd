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
var jump_held := false
var game_started := false
var sensitivity_step := 0.0005

func _ready() -> void:
	process_mode = Node.PROCESS_MODE_ALWAYS
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	screen_size = get_viewport().get_visible_rect().size
	get_tree().paused = true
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
			if not game_started:
				if Rect2(screen_size.x * 0.5 - 145, screen_size.y * 0.62, 290, 90).has_point(event.position):
					game_started = true
					get_tree().paused = false
					queue_redraw()
				return
			if get_tree().paused:
				_handle_pause_touch(event.position)
				return
			if event.position.x >= screen_size.x - 112 and event.position.y <= 92:
				_open_pause_menu()
				return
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
	_draw_button(Vector2(w - 80, h - 82), "蛛丝")
	_draw_button(Vector2(w - 220, h - 68), "跳跃")
	_draw_button(Vector2(w - 80, h - 220), "闪避")
	_draw_button(Vector2(w - 220, h - 176), "加速")
	draw_circle(Vector2(w - 64, 54), 34, Color(0.08, 0.12, 0.2, 0.65))
	draw_string(ThemeDB.fallback_font, Vector2(w - 82, 61), "暂停", HORIZONTAL_ALIGNMENT_LEFT, 40, 17, Color.WHITE)

func _draw_main_menu(w: float, h: float) -> void:
	draw_rect(Rect2(Vector2.ZERO, Vector2(w, h)), Color(0.015, 0.025, 0.05, 0.94), true)
	draw_string(ThemeDB.fallback_font, Vector2(0, h * 0.34), "胖蛛侠", HORIZONTAL_ALIGNMENT_CENTER, w, 64, Color(0.95, 0.20, 0.20))
	draw_string(ThemeDB.fallback_font, Vector2(0, h * 0.43), "陈柄亨 · CXY终结者", HORIZONTAL_ALIGNMENT_CENTER, w, 25, Color(0.88, 0.92, 1.0))
	draw_rect(Rect2(w * 0.5 - 145, h * 0.62, 290, 90), Color(0.65, 0.10, 0.15, 0.95), true)
	draw_string(ThemeDB.fallback_font, Vector2(0, h * 0.62 + 57), "开始游戏", HORIZONTAL_ALIGNMENT_CENTER, w, 30, Color.WHITE)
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

func _draw_button(center: Vector2, label: String) -> void:
	draw_circle(center, 48, Color(0.08, 0.12, 0.2, 0.58))
	draw_arc(center, 48, 0, TAU, 48, Color(0.75, 0.88, 1.0, 0.85), 2.0)
	draw_string(ThemeDB.fallback_font, center + Vector2(-28, 6), label, HORIZONTAL_ALIGNMENT_LEFT, 70, 18, Color.WHITE)
