extends Node3D

func _ready() -> void:
	_build_environment()
	_build_city()
	var player := SpiderPlayer.new()
	player.name = "ChenBingheng"
	player.position = Vector3(0, 1, -8)
	add_child(player)
	# Keep the HUD in a dedicated topmost canvas layer. A Control directly
	# under the SceneTree root can inherit an unexpected canvas/layout state
	# on some mobile exports.
	var hud_layer := CanvasLayer.new()
	hud_layer.name = "HUDLayer"
	hud_layer.layer = 100
	get_tree().root.add_child(hud_layer)
	var hud := SpiderTouchHUD.new()
	hud.name = "TouchHUD"
	hud.player = player
	hud_layer.add_child(hud)
	_build_boss_marker()

func _build_environment() -> void:
	var world := WorldEnvironment.new()
	var environment := Environment.new()
	environment.background_mode = Environment.BG_SKY
	var sky := Sky.new()
	var sky_material := ProceduralSkyMaterial.new()
	sky_material.sky_top_color = Color(0.18, 0.34, 0.58)
	sky_material.sky_horizon_color = Color(0.66, 0.78, 0.88)
	sky.sky_material = sky_material
	environment.sky = sky
	environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	environment.ambient_light_color = Color(0.62, 0.68, 0.78)
	environment.ambient_light_energy = 0.65
	world.environment = environment
	add_child(world)
	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48, -32, 0)
	sun.light_energy = 1.25
	sun.shadow_enabled = true
	add_child(sun)

func _material(color_value: Color, roughness_value := 0.82) -> StandardMaterial3D:
	var material := StandardMaterial3D.new()
	material.albedo_color = color_value
	material.roughness = roughness_value
	return material

func _box(parent: Node3D, pos: Vector3, size: Vector3, material: Material, collision := false) -> void:
	var mesh_instance := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size = size
	mesh_instance.mesh = mesh
	mesh_instance.position = pos
	mesh_instance.material_override = material
	parent.add_child(mesh_instance)
	if collision:
		var body := StaticBody3D.new()
		body.position = pos
		var shape := CollisionShape3D.new()
		var box_shape := BoxShape3D.new()
		box_shape.size = size
		shape.shape = box_shape
		body.add_child(shape)
		parent.add_child(body)

func _build_city() -> void:
	var ground := _material(Color(0.22, 0.25, 0.27))
	_box(self, Vector3(0, -0.35, 12), Vector3(150, 0.7, 150), ground, true)
	var road := _material(Color(0.075, 0.085, 0.10))
	_box(self, Vector3(0, 0.015, 15), Vector3(16, 0.08, 130), road)
	var sidewalk := _material(Color(0.42, 0.43, 0.42))
	for side in [-1.0, 1.0]:
		_box(self, Vector3(side * 10, 0.08, 15), Vector3(4, 0.22, 130), sidewalk, true)
		for i in range(7):
			var z := -35.0 + i * 17.0
			var height := 12.0 + float((i * 7 + int(side * 3)) % 4) * 3.5
			var width := 8.0 + float(i % 3) * 2.0
			var facade := _material(Color(0.32 + 0.035 * float(i % 4), 0.36, 0.42 + 0.025 * float(i % 3)))
			var building_pos := Vector3(side * (18.0 + width * 0.5), height * 0.5, z)
			_box(self, building_pos, Vector3(width, height, 12), facade, true)
			var window_mat := _material(Color(0.10, 0.20, 0.29), 0.28)
			for floor_index in range(1, int(height / 3.0)):
				for column in range(2):
					var x := building_pos.x + (float(column) - 0.5) * width * 0.48
					_box(self, Vector3(x, floor_index * 3.0, z - 6.06), Vector3(1.7, 1.25, 0.08), window_mat)
	# Street markings
	var line_mat := _material(Color(0.88, 0.86, 0.72))
	for i in range(15):
		_box(self, Vector3(0, 0.07, -42 + i * 8), Vector3(0.16, 0.025, 3.2), line_mat)
	# A handful of rooftop/side anchors are deliberately exposed for web targeting.
	var anchor_mat := _material(Color(0.85, 0.45, 0.12), 0.4)
	for side in [-1.0, 1.0]:
		for i in range(5):
			var anchor_body := StaticBody3D.new()
			anchor_body.position = Vector3(side * 18, 14 + float(i % 2) * 4, -25 + i * 13)
			var shape := CollisionShape3D.new()
			var sphere := SphereShape3D.new()
			sphere.radius = 1.4
			shape.shape = sphere
			anchor_body.add_child(shape)
			add_child(anchor_body)
			var marker := MeshInstance3D.new()
			var marker_mesh := SphereMesh.new()
			marker_mesh.radius = 0.42
			marker.mesh = marker_mesh
			marker.material_override = anchor_mat
			anchor_body.add_child(marker)

func _build_boss_marker() -> void:
	var boss := Node3D.new()
	boss.name = "CXY_Terminator"
	boss.position = Vector3(0, 0, -48)
	add_child(boss)
	var collider := CollisionShape3D.new()
	var collision_shape := CapsuleShape3D.new()
	collision_shape.radius = 1.1
	collision_shape.height = 4.0
	collider.shape = collision_shape
	collider.position.y = 2.0
	boss.add_child(collider)
	var body := MeshInstance3D.new()
	var mesh := CapsuleMesh.new()
	mesh.radius = 1.1
	mesh.height = 4.0
	body.mesh = mesh
	body.position.y = 2.0
	body.material_override = _material(Color(0.10, 0.08, 0.16))
	boss.add_child(body)
	var label := Label3D.new()
	label.text = "陈彦宇 — CXY终结者"
	label.position.y = 4.6
	label.font_size = 48
	boss.add_child(label)
