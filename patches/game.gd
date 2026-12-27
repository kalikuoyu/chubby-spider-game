extends Node3D

const PLAYER_SCRIPT = preload("res://scripts/player.gd")
const UI_SCRIPT = preload("res://scripts/touch_ui.gd")

var player: CharacterBody3D
var city_root: Node3D
var ui: CanvasLayer
var boss: Node3D
var sun: DirectionalLight3D
var facade_texture: Texture2D
var asphalt_texture: Texture2D
var sidewalk_texture: Texture2D
var rooftop_texture: Texture2D

func _ready() -> void:
	facade_texture = load("res://assets/generated/city_facade.png") as Texture2D
	asphalt_texture = load("res://assets/generated/asphalt.png") as Texture2D
	sidewalk_texture = load("res://assets/generated/sidewalk.png") as Texture2D
	rooftop_texture = load("res://assets/generated/rooftop.png") as Texture2D
	_build_world()
	_build_player()
	_build_boss()
	_add_lighting()
	_build_ui()
	call_deferred("_activate_player_camera")
	player.set_physics_process(false)
	get_tree().paused = true
	ui.call("show_main_menu")

func _activate_player_camera() -> void:
	if is_instance_valid(player) and player.has_method("activate_camera"):
		player.activate_camera()

func start_game() -> void:
	get_tree().paused = false
	if is_instance_valid(player):
		player.set_physics_process(true)
	if is_instance_valid(ui):
		ui.call("show_hud")

func pause_game() -> void:
	get_tree().paused = true
	if is_instance_valid(ui):
		ui.call("show_pause_menu")

func resume_game() -> void:
	get_tree().paused = false
	if is_instance_valid(player):
		player.set_physics_process(true)
	if is_instance_valid(ui):
		ui.call("show_hud")

func return_to_main_menu() -> void:
	get_tree().paused = true
	if is_instance_valid(player):
		player.set_physics_process(false)
		player.set_move_input(Vector2.ZERO)
	if is_instance_valid(ui):
		ui.call("show_main_menu")

func set_camera_sensitivity(value: float) -> void:
	if is_instance_valid(player):
		player.look_sensitivity = clamp(value, 0.4, 1.8)

func set_shadows_enabled(enabled: bool) -> void:
	if is_instance_valid(sun):
		sun.shadow_enabled = enabled

func _build_world() -> void:
	city_root = Node3D.new()
	city_root.name = "City"
	add_child(city_root)

	var ground := StaticBody3D.new()
	var plane_mesh := MeshInstance3D.new()
	var plane := PlaneMesh.new()
	plane.size = Vector2(420.0, 420.0)
	plane_mesh.mesh = plane
	var ground_mat := StandardMaterial3D.new()
	ground_mat.albedo_color = Color(0.36, 0.40, 0.43)
	if sidewalk_texture != null:
		ground_mat.albedo_texture = sidewalk_texture
	ground_mat.uv1_scale = Vector3(24.0, 24.0, 1.0)
	ground_mat.roughness = 0.96
	plane_mesh.material_override = ground_mat
	ground.add_child(plane_mesh)
	var ground_col := CollisionShape3D.new()
	var ground_shape := BoxShape3D.new()
	ground_shape.size = Vector3(420.0, 0.2, 420.0)
	ground_col.shape = ground_shape
	ground_col.position.y = -0.1
	ground.add_child(ground_col)
	city_root.add_child(ground)

	_add_box(city_root, Vector3(0.0, 0.02, -18.0), Vector3(20.0, 0.05, 300.0), Color.WHITE, false, asphalt_texture)
	_add_box(city_root, Vector3(-12.5, 0.04, -18.0), Vector3(5.0, 0.08, 300.0), Color.WHITE, false, sidewalk_texture)
	_add_box(city_root, Vector3(12.5, 0.04, -18.0), Vector3(5.0, 0.08, 300.0), Color.WHITE, false, sidewalk_texture)
	_add_box(city_root, Vector3(0.0, 0.075, -18.0), Vector3(0.16, 0.025, 290.0), Color(1.0, 0.78, 0.18), false)

	for z in range(-150, 130, 18):
		_add_box(city_root, Vector3(-5.0, 0.075, float(z)), Vector3(0.11, 0.025, 7.0), Color(0.88, 0.89, 0.88), false)
		_add_box(city_root, Vector3(5.0, 0.075, float(z)), Vector3(0.11, 0.025, 7.0), Color(0.88, 0.89, 0.88), false)
	for z in range(-130, 120, 32):
		_add_lamp(Vector3(-15.5, 0.0, float(z)))
		_add_lamp(Vector3(15.5, 0.0, float(z)))

	# Buildings are intentionally brought close to the spawn view so the first frame cannot be empty sky.
	_add_building(Vector3(-12.0, 13.0, -22.0), Vector3(12.0, 26.0, 15.0), Color(0.92, 0.96, 1.0))
	_add_building(Vector3(12.0, 17.0, -29.0), Vector3(12.0, 34.0, 16.0), Color(1.0, 0.95, 0.87))
	_add_building(Vector3(-14.0, 21.0, -56.0), Vector3(14.0, 42.0, 18.0), Color(0.90, 0.95, 1.0))
	_add_building(Vector3(15.0, 25.0, -68.0), Vector3(15.0, 50.0, 18.0), Color(0.93, 0.96, 1.0))
	_add_building(Vector3(0.0, 40.0, -112.0), Vector3(24.0, 80.0, 22.0), Color(0.95, 0.97, 1.0))

	var rng := RandomNumberGenerator.new()
	rng.seed = 20261227
	for x in [-48.0, -34.0, 34.0, 48.0]:
		for z in range(-160, 145, 30):
			var height: float = rng.randf_range(22.0, 58.0)
			var width: float = rng.randf_range(10.0, 15.0)
			var depth: float = rng.randf_range(12.0, 19.0)
			_add_building(Vector3(x + rng.randf_range(-2.0, 2.0), height * 0.5, float(z)), Vector3(width, height, depth), Color(0.9, 0.94, 1.0))

func _add_box(parent: Node3D, pos: Vector3, size: Vector3, color: Color, collision: bool = true, texture: Texture2D = null) -> StaticBody3D:
	var body := StaticBody3D.new()
	body.position = pos
	var mesh_instance := MeshInstance3D.new()
	var box := BoxMesh.new()
	box.size = size
	mesh_instance.mesh = box
	var mat := StandardMaterial3D.new()
	mat.albedo_color = color
	mat.roughness = 0.82
	if texture != null:
		mat.albedo_texture = texture
		mat.uv1_scale = Vector3(max(1.0, size.x / 14.0), max(1.0, size.y / 22.0), max(1.0, size.z / 14.0))
	mesh_instance.material_override = mat
	body.add_child(mesh_instance)
	if collision:
		var shape_node := CollisionShape3D.new()
		var shape := BoxShape3D.new()
		shape.size = size
		shape_node.shape = shape
		body.add_child(shape_node)
	parent.add_child(body)
	return body

func _add_building(pos: Vector3, size: Vector3, tint: Color) -> void:
	var body := _add_box(city_root, pos, size, tint, true, facade_texture)
	body.name = "WebAnchorBuilding"
	body.add_to_group("web_anchors")

	var roof := MeshInstance3D.new()
	var roof_mesh := BoxMesh.new()
	roof_mesh.size = Vector3(size.x * 1.04, 0.55, size.z * 1.04)
	roof.mesh = roof_mesh
	roof.position.y = size.y * 0.5 + 0.28
	var roof_mat := StandardMaterial3D.new()
	roof_mat.albedo_color = Color(0.25, 0.29, 0.33)
	if rooftop_texture != null:
		roof_mat.albedo_texture = rooftop_texture
	roof_mat.uv1_scale = Vector3(2.0, 2.0, 1.0)
	roof.material_override = roof_mat
	body.add_child(roof)

	var rng := RandomNumberGenerator.new()
	rng.seed = int(abs(pos.x * 97.0 + pos.z * 31.0)) + 2026
	for i in range(2):
		var unit := MeshInstance3D.new()
		var unit_mesh := BoxMesh.new()
		unit_mesh.size = Vector3(rng.randf_range(1.4, 2.6), rng.randf_range(1.0, 2.4), rng.randf_range(1.4, 2.6))
		unit.mesh = unit_mesh
		unit.position = Vector3(rng.randf_range(-size.x * 0.25, size.x * 0.25), size.y * 0.5 + unit_mesh.size.y * 0.5 + 0.55, rng.randf_range(-size.z * 0.25, size.z * 0.25))
		var mat := StandardMaterial3D.new()
		mat.albedo_color = Color(0.34, 0.4, 0.47)
		unit.material_override = mat
		body.add_child(unit)

func _add_lamp(pos: Vector3) -> void:
	var pole := MeshInstance3D.new()
	var pole_mesh := CylinderMesh.new()
	pole_mesh.top_radius = 0.07
	pole_mesh.bottom_radius = 0.10
	pole_mesh.height = 6.2
	pole.mesh = pole_mesh
	pole.position = pos + Vector3(0.0, 3.1, 0.0)
	var metal := StandardMaterial3D.new()
	metal.albedo_color = Color(0.12, 0.15, 0.19)
	metal.metallic = 0.58
	pole.material_override = metal
	city_root.add_child(pole)

	var arm := MeshInstance3D.new()
	var arm_mesh := BoxMesh.new()
	arm_mesh.size = Vector3(1.5, 0.08, 0.08)
	arm.mesh = arm_mesh
	arm.position = pos + Vector3(0.72, 5.95, 0.0)
	arm.material_override = metal
	city_root.add_child(arm)

	var bulb := MeshInstance3D.new()
	var bulb_mesh := SphereMesh.new()
	bulb_mesh.radius = 0.22
	bulb_mesh.height = 0.44
	bulb.mesh = bulb_mesh
	bulb.position = pos + Vector3(1.42, 5.82, 0.0)
	var glow := StandardMaterial3D.new()
	glow.albedo_color = Color(1.0, 0.86, 0.62)
	glow.emission_enabled = true
	glow.emission = Color(1.0, 0.72, 0.36)
	glow.emission_energy_multiplier = 1.1
	bulb.material_override = glow
	city_root.add_child(bulb)

func _build_player() -> void:
	player = CharacterBody3D.new()
	player.name = "ChenBingheng"
	player.set_script(PLAYER_SCRIPT)
	player.position = Vector3(0.0, 2.0, 12.0)
	add_child(player)

func _build_boss() -> void:
	boss = Node3D.new()
	boss.name = "CXYTerminator"
	boss.position = Vector3(0.0, 1.0, -82.0)
	add_child(boss)
	_make_boss(boss)

func _make_boss(root: Node3D) -> void:
	_add_sphere(root, Vector3(0.0, 1.25, 0.0), Vector3(0.95, 1.05, 0.62), Color(0.12, 0.16, 0.2))
	_add_sphere(root, Vector3(0.0, 1.0, 0.12), Vector3(0.85, 0.72, 0.58), Color(0.88, 0.48, 0.35))
	_add_sphere(root, Vector3(0.0, 2.65, 0.0), Vector3(0.72, 0.78, 0.68), Color(0.82, 0.6, 0.48))
	for x in [-0.72, 0.72]:
		_add_sphere(root, Vector3(x, 1.35, 0.0), Vector3(0.34, 0.78, 0.34), Color(0.12, 0.16, 0.2))
		_add_sphere(root, Vector3(x * 0.55, 0.28, 0.0), Vector3(0.34, 0.72, 0.38), Color(0.04, 0.08, 0.16))
	for x in [-0.24, 0.24]:
		_add_sphere(root, Vector3(x, 2.72, 0.58), Vector3(0.09, 0.11, 0.05), Color(0.04, 0.04, 0.04))

func _add_sphere(parent: Node3D, pos: Vector3, scale_v: Vector3, color: Color) -> void:
	var mesh_instance := MeshInstance3D.new()
	var sphere := SphereMesh.new()
	sphere.radius = 0.5
	sphere.height = 1.0
	mesh_instance.mesh = sphere
	mesh_instance.position = pos
	mesh_instance.scale = scale_v * 2.0
	var mat := StandardMaterial3D.new()
	mat.albedo_color = color
	mat.roughness = 0.72
	mesh_instance.material_override = mat
	parent.add_child(mesh_instance)

func _build_ui() -> void:
	ui = CanvasLayer.new()
	ui.set_script(UI_SCRIPT)
	ui.set("player_path", NodePath("../ChenBingheng"))
	add_child(ui)

func _add_lighting() -> void:
	sun = DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48.0, -32.0, 0.0)
	sun.light_energy = 1.35
	sun.shadow_enabled = true
	sun.directional_shadow_mode = DirectionalLight3D.SHADOW_PARALLEL_4_SPLITS
	sun.directional_shadow_max_distance = 145.0
	sun.shadow_bias = 0.045
	sun.shadow_normal_bias = 1.1
	add_child(sun)

	var world_environment := WorldEnvironment.new()
	var environment := Environment.new()
	environment.background_mode = Environment.BG_SKY
	var sky := Sky.new()
	var sky_material := ProceduralSkyMaterial.new()
	sky_material.sky_top_color = Color(0.1, 0.27, 0.52)
	sky_material.sky_horizon_color = Color(0.72, 0.82, 0.91)
	sky_material.ground_bottom_color = Color(0.1, 0.12, 0.15)
	sky_material.ground_horizon_color = Color(0.52, 0.59, 0.66)
	sky.sky_material = sky_material
	environment.sky = sky
	environment.ambient_light_source = Environment.AMBIENT_SOURCE_SKY
	environment.ambient_light_energy = 0.72
	environment.tonemap_mode = Environment.TONE_MAPPER_FILMIC
	environment.fog_enabled = true
	environment.fog_light_color = Color(0.55, 0.67, 0.78)
	environment.fog_density = 0.0018
	environment.glow_enabled = true
	environment.glow_intensity = 0.28
	world_environment.environment = environment
	add_child(world_environment)

func _process(_delta: float) -> void:
	if is_instance_valid(player) and is_instance_valid(boss):
		boss.look_at(Vector3(player.global_position.x, boss.global_position.y, player.global_position.z), Vector3.UP)
