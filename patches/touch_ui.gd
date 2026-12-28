extends CanvasLayer

var player_path: NodePath
var player: CharacterBody3D
var rage_bar: ProgressBar
var rage_label: Label
var status_label: Label
var joystick: Control
var hud_root: Control
var root_control: Control
var page_overlay: Control
var stick_vector: Vector2 = Vector2.ZERO
var stick_touch: int = -1
var look_touch: int = -1
var mouse_look_active: bool = false
var menu_mode: String = "main"
var settings_return_mode: String = "main"
var sensitivity_label: Label
var game_controller: Node

func _ready() -> void:
	process_mode = Node.PROCESS_MODE_ALWAYS
	player = get_node_or_null(player_path) as CharacterBody3D
	game_controller = get_parent()
	_build_interface()

func _build_interface() -> void:
	root_control = Control.new()
	root_control.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	root_control.mouse_filter = Control.MOUSE_FILTER_PASS
	add_child(root_control)

	hud_root = Control.new()
	hud_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	hud_root.mouse_filter = Control.MOUSE_FILTER_PASS
	root_control.add_child(hud_root)

	var view := get_viewport().get_visible_rect().size
	var title := Label.new()
	title.text = "胖蛛侠：CXY终结者"
	title.position = Vector2(22.0, 14.0)
	title.add_theme_font_size_override("font_size", 21)
	hud_root.add_child(title)

	status_label = Label.new()
	status_label.position = Vector2(22.0, 44.0)
	status_label.add_theme_font_size_override("font_size", 14)
	hud_root.add_child(status_label)

	rage_label = Label.new()
	rage_label.text = "浪气值 0%"
	rage_label.position = Vector2(22.0, 70.0)
	rage_label.add_theme_font_size_override("font_size", 16)
	hud_root.add_child(rage_label)

	rage_bar = ProgressBar.new()
	rage_bar.position = Vector2(22.0, 96.0)
	rage_bar.size = Vector2(190.0, 13.0)
	rage_bar.max_value = 100.0
	rage_bar.show_percentage = false
	hud_root.add_child(rage_bar)

	var hint := Label.new()
	hint.text = "左侧移动 · 右侧滑动转视角 · 蛛丝挂楼后摆荡"
	hint.position = Vector2(22.0, 117.0)
	hint.add_theme_font_size_override("font_size", 12)
	hint.modulate = Color(0.84, 0.91, 1.0, 0.92)
	hud_root.add_child(hint)

	joystick = Control.new()
	joystick.position = Vector2(26.0, view.y - 178.0)
	joystick.size = Vector2(152.0, 152.0)
	joystick.mouse_filter = Control.MOUSE_FILTER_IGNORE
	joystick.draw.connect(_draw_joystick.bind(joystick))
	hud_root.add_child(joystick)

	_add_action_button("射蛛丝", Vector2(-226.0, -148.0), Vector2(100.0, 54.0), "web")
	_add_action_button("松开", Vector2(-116.0, -148.0), Vector2(92.0, 54.0), "release")
	_add_action_button("加速", Vector2(-226.0, -82.0), Vector2(100.0, 54.0), "boost")
	_add_action_button("跳跃", Vector2(-116.0, -82.0), Vector2(92.0, 54.0), "jump")

	var pause_button := Button.new()
	pause_button.text = "Ⅱ"
	pause_button.size = Vector2(62.0, 54.0)
	pause_button.anchor_left = 1.0
	pause_button.anchor_right = 1.0
	pause_button.position = Vector2(-82.0, 16.0)
	pause_button.focus_mode = Control.FOCUS_NONE
	pause_button.toggle_mode = false
	pause_button.action_mode = BaseButton.ACTION_MODE_BUTTON_RELEASE
	pause_button.add_theme_font_size_override("font_size", 22)
	pause_button.pressed.connect(_on_pause_pressed)
	pause_button.button_up.connect(_reset_button_visual.bind(pause_button))
	_style_action_button(pause_button)
	hud_root.add_child(pause_button)

	var boss_hint := Label.new()
	boss_hint.text = "远处高楼：CXY终结者活动区域"
	boss_hint.position = Vector2(22.0, view.y - 24.0)
	boss_hint.add_theme_font_size_override("font_size", 12)
	hud_root.add_child(boss_hint)

	hud_root.visible = false

func _style_action_button(button: Button) -> void:
	var normal := StyleBoxFlat.new()
	normal.bg_color = Color(0.035, 0.09, 0.17, 0.82)
	normal.border_color = Color(0.62, 0.82, 1.0, 0.88)
	normal.set_border_width_all(2)
	normal.set_corner_radius_all(14)
	button.add_theme_stylebox_override("normal", normal)
	var hover := normal.duplicate() as StyleBoxFlat
	hover.bg_color = Color(0.08, 0.18, 0.30, 0.9)
	button.add_theme_stylebox_override("hover", hover)
	var pressed := normal.duplicate() as StyleBoxFlat
	pressed.bg_color = Color(0.18, 0.36, 0.54, 0.96)
	button.add_theme_stylebox_override("pressed", pressed)
	button.add_theme_color_override("font_color", Color(0.96, 0.98, 1.0))
	button.add_theme_color_override("font_pressed_color", Color.WHITE)

func _add_action_button(caption: String, offset: Vector2, button_size: Vector2, action: String) -> void:
	var button := Button.new()
	button.text = caption
	button.size = button_size
	button.anchor_left = 1.0
	button.anchor_right = 1.0
	button.anchor_top = 1.0
	button.anchor_bottom = 1.0
	button.position = offset
	button.focus_mode = Control.FOCUS_NONE
	button.toggle_mode = false
	button.action_mode = BaseButton.ACTION_MODE_BUTTON_RELEASE
	button.keep_pressed_outside = false
	button.add_theme_font_size_override("font_size", 17)
	_style_action_button(button)
	button.pressed.connect(_on_action_pressed.bind(action, button))
	button.button_up.connect(_reset_button_visual.bind(button))
	hud_root.add_child(button)

func _reset_button_visual(button: Button) -> void:
	button.set_pressed_no_signal(false)

func _on_action_pressed(action: String, button: Button) -> void:
	if is_instance_valid(player):
		match action:
			"web":
				player.fire_web()
			"release":
				player.release_web()
			"boost":
				player.boost()
			"jump":
				player.jump()
	# These are momentary controls, never toggle controls.
	button.set_pressed_no_signal(false)

func _on_pause_pressed() -> void:
	if game_controller != null and game_controller.has_method("pause_game"):
		game_controller.pause_game()

func _draw_joystick(control: Control) -> void:
	var center := control.size * 0.5
	control.draw_circle(center, 66.0, Color(0.03, 0.06, 0.11, 0.42))
	control.draw_arc(center, 66.0, 0.0, TAU, 56, Color(0.82, 0.91, 1.0, 0.75), 3.0)
	control.draw_circle(center + stick_vector * 42.0, 28.0, Color(0.75, 0.86, 1.0, 0.78))

func _make_page(title_text: String, subtitle_text: String) -> VBoxContainer:
	if is_instance_valid(page_overlay):
		page_overlay.queue_free()
	page_overlay = Control.new()
	page_overlay.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	page_overlay.mouse_filter = Control.MOUSE_FILTER_STOP
	root_control.add_child(page_overlay)

	var dim := ColorRect.new()
	dim.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	dim.color = Color(0.015, 0.025, 0.05, 0.76)
	dim.mouse_filter = Control.MOUSE_FILTER_STOP
	page_overlay.add_child(dim)

	var center := CenterContainer.new()
	center.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	center.mouse_filter = Control.MOUSE_FILTER_PASS
	page_overlay.add_child(center)

	var panel := PanelContainer.new()
	var view := get_viewport().get_visible_rect().size
	panel.custom_minimum_size = Vector2(min(420.0, view.x - 40.0), 0.0)
	var panel_style := StyleBoxFlat.new()
	panel_style.bg_color = Color(0.045, 0.075, 0.12, 0.97)
	panel_style.border_color = Color(0.32, 0.55, 0.76, 0.95)
	panel_style.set_border_width_all(2)
	panel_style.set_corner_radius_all(22)
	panel_style.content_margin_left = 24.0
	panel_style.content_margin_right = 24.0
	panel_style.content_margin_top = 22.0
	panel_style.content_margin_bottom = 22.0
	panel.add_theme_stylebox_override("panel", panel_style)
	center.add_child(panel)

	var content := VBoxContainer.new()
	content.add_theme_constant_override("separation", 12)
	panel.add_child(content)

	var title := Label.new()
	title.text = title_text
	title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	title.add_theme_font_size_override("font_size", 28)
	title.add_theme_color_override("font_color", Color(0.95, 0.97, 1.0))
	content.add_child(title)

	var subtitle := Label.new()
	subtitle.text = subtitle_text
	subtitle.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	subtitle.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	subtitle.add_theme_font_size_override("font_size", 13)
	subtitle.add_theme_color_override("font_color", Color(0.68, 0.78, 0.89))
	content.add_child(subtitle)
	return content

func _menu_button(parent: VBoxContainer, caption: String, callback: Callable) -> void:
	var button := Button.new()
	button.text = caption
	button.custom_minimum_size = Vector2(0.0, 48.0)
	button.focus_mode = Control.FOCUS_NONE
	button.toggle_mode = false
	button.action_mode = BaseButton.ACTION_MODE_BUTTON_RELEASE
	button.add_theme_font_size_override("font_size", 18)
	_style_action_button(button)
	button.pressed.connect(callback)
	button.button_up.connect(_reset_button_visual.bind(button))
	parent.add_child(button)

func show_main_menu() -> void:
	menu_mode = "main"
	hud_root.visible = false
	var page := _make_page("胖蛛侠", "陈柄亨 · 对抗 CXY终结者\n第三人称城市蛛丝摆荡")
	_menu_button(page, "开始游戏", _start_from_menu)
	_menu_button(page, "设置", _open_settings_from_main)
	_menu_button(page, "退出游戏", _quit_game)

func show_pause_menu() -> void:
	menu_mode = "pause"
	hud_root.visible = false
	var page := _make_page("游戏暂停", "游戏已暂停，调整完设置后继续")
	_menu_button(page, "继续游戏", _resume_game)
	_menu_button(page, "设置", _open_settings_from_pause)
	_menu_button(page, "返回主界面", _return_to_main)
	
func show_hud() -> void:
	menu_mode = "playing"
	if is_instance_valid(page_overlay):
		page_overlay.queue_free()
		page_overlay = null
	hud_root.visible = true

func _start_from_menu() -> void:
	if game_controller != null and game_controller.has_method("start_game"):
		game_controller.start_game()

func _resume_game() -> void:
	if game_controller != null and game_controller.has_method("resume_game"):
		game_controller.resume_game()

func _return_to_main() -> void:
	if game_controller != null and game_controller.has_method("return_to_main_menu"):
		game_controller.return_to_main_menu()

func _quit_game() -> void:
	get_tree().quit()

func _open_settings_from_main() -> void:
	settings_return_mode = "main"
	show_settings()

func _open_settings_from_pause() -> void:
	settings_return_mode = "pause"
	show_settings()

func show_settings() -> void:
	menu_mode = "settings"
	var page := _make_page("设置", "触控与画面选项")
	sensitivity_label = Label.new()
	var current_sensitivity: float = 1.0
	if is_instance_valid(player):
		current_sensitivity = player.look_sensitivity
	sensitivity_label.text = "镜头灵敏度：%.1fx" % current_sensitivity
	sensitivity_label.add_theme_font_size_override("font_size", 16)
	page.add_child(sensitivity_label)

	var slider := HSlider.new()
	slider.min_value = 0.4
	slider.max_value = 1.8
	slider.step = 0.05
	slider.value = current_sensitivity
	slider.custom_minimum_size = Vector2(0.0, 30.0)
	slider.value_changed.connect(_on_sensitivity_changed)
	page.add_child(slider)

	var shadow_toggle := CheckButton.new()
	shadow_toggle.text = "实时阴影"
	shadow_toggle.button_pressed = true
	shadow_toggle.add_theme_font_size_override("font_size", 16)
	shadow_toggle.toggled.connect(_on_shadows_toggled)
	page.add_child(shadow_toggle)

	if settings_return_mode == "pause":
		_menu_button(page, "返回游戏", _resume_game)
	else:
		_menu_button(page, "返回主界面", show_main_menu)

func _on_sensitivity_changed(value: float) -> void:
	if is_instance_valid(player):
		player.look_sensitivity = value
	if is_instance_valid(sensitivity_label):
		sensitivity_label.text = "镜头灵敏度：%.1fx" % value

func _on_shadows_toggled(enabled: bool) -> void:
	if game_controller != null and game_controller.has_method("set_shadows_enabled"):
		game_controller.set_shadows_enabled(enabled)

func _is_inside_joystick_circle(pos: Vector2) -> bool:
	if not is_instance_valid(joystick):
		return false
	var center: Vector2 = joystick.global_position + joystick.size * 0.5
	# Match the visible joystick's circular base, with a tiny touch tolerance.
	var radius: float = min(joystick.size.x, joystick.size.y) * 0.5 + 3.0
	return pos.distance_squared_to(center) <= radius * radius

func _is_stick_zone(pos: Vector2) -> bool:
	return _is_inside_joystick_circle(pos)

func _is_look_zone(pos: Vector2, viewport: Vector2) -> bool:
	# The joystick circle has priority over camera look, even on narrow phone screens.
	if _is_inside_joystick_circle(pos):
		return false
	if pos.x < viewport.x * 0.42:
		return false
	if pos.x >= viewport.x - 125.0 and pos.y < 90.0:
		return false
	return pos.y > 90.0 and pos.y < viewport.y - 205.0

func _set_stick_from_screen(pos: Vector2) -> void:
	var local := pos - joystick.position
	stick_vector = ((local - joystick.size * 0.5) / 56.0).limit_length(1.0)
	if is_instance_valid(player):
		player.set_move_input(stick_vector)
	joystick.queue_redraw()

func _input(event: InputEvent) -> void:
	if menu_mode != "playing" or not is_instance_valid(player):
		return
	var view := get_viewport().get_visible_rect().size
	if event is InputEventScreenTouch:
		if event.pressed:
			# Claim touches in the joystick circle first. They can never become camera-look touches.
			if _is_stick_zone(event.position):
				if stick_touch == -1:
					stick_touch = event.index
					_set_stick_from_screen(event.position)
				get_viewport().set_input_as_handled()
				return
			if look_touch == -1 and _is_look_zone(event.position, view):
				look_touch = event.index
				player.set_look_touch_active(true)
		else:
			if event.index == stick_touch:
				stick_touch = -1
				stick_vector = Vector2.ZERO
				player.set_move_input(Vector2.ZERO)
				joystick.queue_redraw()
				get_viewport().set_input_as_handled()
			if event.index == look_touch:
				look_touch = -1
				player.set_look_touch_active(false)
	elif event is InputEventScreenDrag:
		if event.index == stick_touch:
			_set_stick_from_screen(event.position)
			get_viewport().set_input_as_handled()
		elif event.index == look_touch:
			# If the look finger enters the joystick circle, cancel its look ownership.
			if _is_inside_joystick_circle(event.position):
				look_touch = -1
				player.set_look_touch_active(false)
			else:
				player.look_drag(event.relative)
	elif event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_RIGHT:
		mouse_look_active = event.pressed
		player.set_look_touch_active(mouse_look_active)
	elif event is InputEventMouseMotion and mouse_look_active:
		player.look_drag(event.relative)

func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventKey and event.pressed and (event.keycode == KEY_ESCAPE or event.keycode == KEY_BACK):
		if menu_mode == "playing" and game_controller != null:
			game_controller.pause_game()
		elif menu_mode == "pause" and game_controller != null:
			game_controller.resume_game()

func _process(_delta: float) -> void:
	if is_instance_valid(player) and rage_bar != null:
		rage_bar.value = player.rage
		rage_label.text = "浪气值 %d%%" % int(player.rage)
		status_label.text = player.status_text
		if player.rage > 50.0:
			rage_label.add_theme_color_override("font_color", Color(1.0, 0.28, 0.22))
		else:
			rage_label.add_theme_color_override("font_color", Color(0.9, 0.95, 1.0))
