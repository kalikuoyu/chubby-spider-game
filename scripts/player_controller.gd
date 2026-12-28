extends CharacterBody3D
class_name SpiderPlayer

@export var move_speed := 8.0
@export var jump_speed := 8.5
@export var swing_acceleration := 23.0
@export var max_web_distance := 65.0
@export var look_sensitivity := 0.003
var rage := 0.0
var move_input := Vector2.ZERO
var camera_yaw := 0.0
var camera_pitch := -0.18
var camera_pivot: Node3D
var camera: Camera3D
var tether_active := false
var tether_point := Vector3.ZERO
var tether_length := 0.0
var rope_mesh: MeshInstance3D
var boost_held := false
var status_text := "探索城市"

func _ready() -> void:
	floor_snap_length = 0.3
	_build_character()
	_build_camera()
	_build_rope()

func _build_character() -> void:
	var shape := CapsuleShape3D.new()
	shape.radius = 0.62
	shape.height = 3.0
	var collider := CollisionShape3D.new()
	collider.shape = shape
	collider.position.y = 1.5
	add_child(collider)
	_add_sphere(Vector3(0, 1.25, 0), Vector3(1.12, 1.12, 0.9), Color(0.78, 0.08, 0.12))
	_add_sphere(Vector3(0, 2.55, 0), Vector3(0.72, 0.74, 0.68), Color(0.78, 0.59, 0.5))
	for side in [-1.0, 1.0]:
		_add_sphere(Vector3(side * 0.78, 1.25, 0), Vector3(0.36, 0.76, 0.38), Color(0.78, 0.08, 0.12))
		_add_sphere(Vector3(side * 0.43, 0.42, 0), Vector3(0.38, 0.72, 0.42), Color(0.08, 0.16, 0.48))
	_add_sphere(Vector3(0, 1.58, -0.48), Vector3(0.15, 0.23, 0.06), Color(0.03, 0.03, 0.04))

func _add_sphere(pos: Vector3, scale_value: Vector3, color_value: Color) -> void:
	var mesh_instance := MeshInstance3D.new()
	var mesh := SphereMesh.new()
	mesh.radius = 0.5
	mesh.height = 1.0
	mesh_instance.mesh = mesh
	mesh_instance.position = pos
	mesh_instance.scale = scale_value * 2.0
	var material := StandardMaterial3D.new()
	material.albedo_color = color_value
	material.roughness = 0.72
	mesh_instance.material_override = material
	add_child(mesh_instance)

func _build_camera() -> void:
	camera_pivot = Node3D.new()
	camera_pivot.position = Vector3(0, 2.25, 0)
	add_child(camera_pivot)
	camera = Camera3D.new()
	camera.position = Vector3(0, 1.0, 7.6)
	camera.fov = 72.0
	camera.current = true
	camera_pivot.add_child(camera)

func _build_rope() -> void:
	rope_mesh = MeshInstance3D.new()
	var cylinder := CylinderMesh.new()
	cylinder.top_radius = 0.025
	cylinder.bottom_radius = 0.025
	cylinder.height = 1.0
	rope_mesh.mesh = cylinder
	var material := StandardMaterial3D.new()
	material.albedo_color = Color(0.88, 0.96, 1.0)
	rope_mesh.material_override = material
	rope_mesh.visible = false
	get_tree().current_scene.add_child(rope_mesh)

func set_move_input(value: Vector2) -> void:
	move_input = value.limit_length(1.0)

func look_drag(delta_position: Vector2) -> void:
	camera_yaw -= delta_position.x * look_sensitivity
	camera_pitch = clampf(camera_pitch - delta_position.y * look_sensitivity, -1.05, 0.42)

func fire_web() -> void:
	if tether_active:
		release_web()
		return
	var origin := camera.global_position
	var direction := -camera.global_transform.basis.z
	var query := PhysicsRayQueryParameters3D.create(origin, origin + direction * max_web_distance)
	query.exclude = [get_rid()]
	var hit := get_world_3d().direct_space_state.intersect_ray(query)
	if hit.is_empty():
		status_text = "没有找到蛛丝锚点"
		return
	tether_point = hit.position
	tether_length = maxf(5.0, global_position.distance_to(tether_point) * 0.94)
	tether_active = true
	status_text = "蛛丝连接成功"
	if rage > 50.0 and randf() < 0.5:
		release_web()
		status_text = "浪气太高！蛛丝意外脱落"

func release_web() -> void:
	tether_active = false
	rope_mesh.visible = false

func jump() -> void:
	if is_on_floor():
		velocity.y = jump_speed
		status_text = "起跳"

func dodge() -> void:
	var forward := -global_transform.basis.z
	velocity += (forward + Vector3.UP * 0.18) * 9.0
	status_text = "闪避"

func _physics_process(delta: float) -> void:
	camera_pivot.rotation = Vector3(camera_pitch, camera_yaw, 0)
	var forward := -camera_pivot.global_transform.basis.z
	var right := camera_pivot.global_transform.basis.x
	var direction := (right * move_input.x + forward * -move_input.y)
	direction.y = 0
	direction = direction.normalized()
	var speed := move_speed * (1.55 if boost_held else 1.0)
	if direction.length() > 0.05:
		velocity.x = move_toward(velocity.x, direction.x * speed, 22.0 * delta)
		velocity.z = move_toward(velocity.z, direction.z * speed, 22.0 * delta)
		if not tether_active:
			rotation.y = lerp_angle(rotation.y, atan2(direction.x, direction.z), 8.0 * delta)
	else:
		velocity.x = move_toward(velocity.x, 0.0, 10.0 * delta)
		velocity.z = move_toward(velocity.z, 0.0, 10.0 * delta)
	if not is_on_floor():
		velocity.y -= 22.0 * delta
	else:
		rage = maxf(0.0, rage - 1.4 * delta)
	if tether_active:
		var chest := global_position + Vector3(0, 2.0, 0)
		var offset := chest - tether_point
		var distance := offset.length()
		if distance > 0.001:
			var radial := offset / distance
			var tangent := direction - radial * direction.dot(radial)
			velocity += tangent * swing_acceleration * delta
			if distance > tether_length:
				global_position -= radial * (distance - tether_length)
				var outward := velocity.dot(radial)
				if outward > 0.0:
					velocity -= radial * outward
		_update_rope()
		if Vector2(velocity.x, velocity.z).length() > 13.0:
			rage = minf(100.0, rage + 0.7 * delta)
	else:
		rope_mesh.visible = false
	move_and_slide()
	if global_position.y < -15.0:
		global_position = Vector3(0, 3, 0)
		velocity = Vector3.ZERO
		release_web()

func _update_rope() -> void:
	var start := global_position + Vector3(0, 2.0, 0)
	var diff := tether_point - start
	if diff.length() < 0.05:
		rope_mesh.visible = false
		return
	rope_mesh.visible = true
	rope_mesh.global_position = (start + tether_point) * 0.5
	rope_mesh.look_at(tether_point, Vector3.UP)
	rope_mesh.rotate_object_local(Vector3.RIGHT, PI / 2.0)
	rope_mesh.scale = Vector3(1, diff.length(), 1)
