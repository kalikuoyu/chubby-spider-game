extends CanvasLayer

var player_path: NodePath
var player: CharacterBody3D
var rage_bar: ProgressBar
var rage_label: Label
var status_label: Label
var joystick: Control
var stick_vector := Vector2.ZERO
var stick_touch := -1
var look_touch := -1
var mouse_look_active := false

func _ready() -> void:
	await get_tree().process_frame
	player = get_node_or_null(player_path)
	_build_ui()

func _build_ui() -> void:
	var root := Control.new()
	root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	root.mouse_filter = Control.MOUSE_FILTER_PASS
	add_child(root)
	var view := get_viewport().get_visible_rect().size

	var title := Label.new()
	title.text = "胖蛛侠：CXY终结者"
	title.position = Vector2(22, 16)
	title.add_theme_font_size_override("font_size", 22)
	root.add_child(title)
	status_label = Label.new()
	status_label.position = Vector2(22, 48)
	status_label.add_theme_font_size_override("font_size", 15)
	root.add_child(status_label)
	rage_label = Label.new()
	rage_label.text = "浪气值 0%"
	rage_label.position = Vector2(22, 76)
	rage_label.add_theme_font_size_override("font_size", 17)
	root.add_child(rage_label)
	rage_bar = ProgressBar.new()
	rage_bar.position = Vector2(22, 103)
	rage_bar.size = Vector2(210, 14)
	rage_bar.max_value = 100
	rage_bar.show_percentage = false
	root.add_child(rage_bar)
	var hint := Label.new()
	hint.text = "左侧移动 · 右侧上半区转视角 · 射丝挂楼后转向摆荡，松开飞出"
	hint.position = Vector2(22, 125)
	hint.add_theme_font_size_override("font_size", 12)
	hint.modulate = Color(0.84, 0.91, 1.0, 0.92)
	root.add_child(hint)

	joystick = Control.new()
	joystick.position = Vector2(30, view.y - 190)
	joystick.size = Vector2(160, 160)
	joystick.mouse_filter = Control.MOUSE_FILTER_IGNORE
	joystick.draw.connect(_draw_joystick.bind(joystick))
	root.add_child(joystick)

	_add_button(root, "射蛛丝", Vector2(-230, -166), Vector2(104, 60), "web")
	_add_button(root, "松开", Vector2(-118, -166), Vector2(94, 60), "release")
	_add_button(root, "加速", Vector2(-230, -96), Vector2(104, 60), "boost")
	_add_button(root, "跳跃", Vector2(-118, -96), Vector2(94, 60), "jump")

	var boss_hint := Label.new()
	boss_hint.text = "远处高楼：CXY终结者活动区域"
	boss_hint.position = Vector2(22, view.y - 27)
	boss_hint.add_theme_font_size_override("font_size", 12)
	root.add_child(boss_hint)

func _add_button(root: Control, caption: String, offset: Vector2, button_size: Vector2, action: String) -> void:
	var b := Button.new()
	b.text = caption
	b.size = button_size
	b.anchor_left = 1.0
	b.anchor_right = 1.0
	b.anchor_top = 1.0
	b.anchor_bottom = 1.0
	b.position = offset
	b.focus_mode = Control.FOCUS_NONE
	b.add_theme_font_size_override("font_size", 17)
	var style := StyleBoxFlat.new()
	style.bg_color = Color(0.035, 0.09, 0.17, 0.82)
	style.border_color = Color(0.62, 0.82, 1.0, 0.88)
	style.set_border_width_all(2)
	style.set_corner_radius_all(14)
	b.add_theme_stylebox_override("normal", style)
	var pressed := style.duplicate() as StyleBoxFlat
	pressed.bg_color = Color(0.12, 0.30, 0.48, 0.95)
	b.add_theme_stylebox_override("pressed", pressed)
	b.button_down.connect(_on_action_down.bind(action))
	root.add_child(b)

func _on_action_down(action: String) -> void:
	if not is_instance_valid(player):
		return
	match action:
		"web": player.fire_web()
		"jump": player.jump()
		"release": player.release_web()
		"boost": player.boost()

func _draw_joystick(control: Control) -> void:
	var center := control.size * 0.5
	control.draw_circle(center, 70, Color(0.03, 0.06, 0.11, 0.42))
	control.draw_arc(center, 70, 0.0, TAU, 56, Color(0.82, 0.91, 1.0, 0.75), 3.0)
	control.draw_circle(center + stick_vector * 44.0, 29, Color(0.75, 0.86, 1.0, 0.78))

func _is_stick_zone(pos: Vector2, viewport: Vector2) -> bool:
	return pos.x < viewport.x * 0.42 and pos.y > viewport.y * 0.42

func _is_look_zone(pos: Vector2, viewport: Vector2) -> bool:
	# Bottom-right action buttons are deliberately excluded from camera input.
	return pos.x >= viewport.x * 0.42 and pos.y < viewport.y - 205.0

func _set_stick_from_screen(pos: Vector2) -> void:
	var local := pos - joystick.position
	stick_vector = ((local - joystick.size * 0.5) / 58.0).limit_length(1.0)
	if is_instance_valid(player):
		player.set_move_input(stick_vector)
	joystick.queue_redraw()

func _input(event: InputEvent) -> void:
	if not is_instance_valid(player):
		return
	var view := get_viewport().get_visible_rect().size
	if event is InputEventScreenTouch:
		if event.pressed:
			if stick_touch == -1 and _is_stick_zone(event.position, view):
				stick_touch = event.index
				_set_stick_from_screen(event.position)
			elif look_touch == -1 and _is_look_zone(event.position, view):
				look_touch = event.index
		else:
			if event.index == stick_touch:
				stick_touch = -1
				stick_vector = Vector2.ZERO
				player.set_move_input(Vector2.ZERO)
				joystick.queue_redraw()
			if event.index == look_touch:
				look_touch = -1
	elif event is InputEventScreenDrag:
		if event.index == stick_touch:
			_set_stick_from_screen(event.position)
		elif event.index == look_touch:
			player.look_drag(event.relative)
	elif event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_RIGHT:
		mouse_look_active = event.pressed
	elif event is InputEventMouseMotion and mouse_look_active:
		player.look_drag(event.relative)

func _process(_delta: float) -> void:
	if is_instance_valid(player):
		rage_bar.value = player.rage
		rage_label.text = "浪气值 %d%%" % int(player.rage)
		status_label.text = player.status_text
		if player.rage > 50.0:
			rage_label.add_theme_color_override("font_color", Color(1.0, 0.28, 0.22))
		else:
			rage_label.add_theme_color_override("font_color", Color(0.9, 0.95, 1.0))
