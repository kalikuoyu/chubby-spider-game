extends CharacterBody3D

@export var walk_speed := 7.2
@export var jump_velocity := 8.5
@export var swing_acceleration := 25.0
var gravity := 22.0
var rage := 0.0
var tether_active := false
var tether_point := Vector3.ZERO
var tether_length := 0.0
var move_input := Vector2.ZERO
var camera_yaw := 0.0
var camera_pitch := -0.16
var target_yaw := 0.0
var target_pitch := -0.16
var camera_pivot: Node3D
var camera: Camera3D
var rope_mesh: MeshInstance3D
var status_text := "探索城市"
var swing_rage_timer := 0.0
var impact_cooldown := 0.0

func _ready() -> void:
	_build_body()
	_build_camera()
	_build_rope()

func _build_body() -> void:
	var hitbox := CollisionShape3D.new()
	var capsule := CapsuleShape3D.new()
	capsule.radius = 0.94
	capsule.height = 3.25
	hitbox.shape = capsule
	hitbox.position = Vector3(0, 1.58, 0)
	add_child(hitbox)

	var red_mat := _texture_material("res://assets/generated/spider_red.png")
	var blue_mat := _texture_material("res://assets/generated/spider_blue.png")
	var skin_mat := StandardMaterial3D.new()
	skin_mat.albedo_color = Color(0.82, 0.62, 0.53)
	skin_mat.roughness = 0.72

	var torso := MeshInstance3D.new()
	var belly := SphereMesh.new()
	belly.radius = 1.0
	belly.height = 1.95
	torso.mesh = belly
	torso.position = Vector3(0, 1.18, 0)
	torso.scale = Vector3(1.18, 1.12, 0.92)
	torso.material_override = red_mat
	add_child(torso)

	# The face plate is generated from the actual portrait reference image.
	_add_part(Vector3(0, 2.58, 0), Vector3(0.74, 0.77, 0.70), skin_mat)
	_add_part(Vector3(-0.70, 2.52, 0.02), Vector3(0.15, 0.25, 0.20), skin_mat)
	_add_part(Vector3(0.70, 2.52, 0.02), Vector3(0.15, 0.25, 0.20), skin_mat)
	var face := MeshInstance3D.new()
	var face_quad := QuadMesh.new()
	face_quad.size = Vector2(1.12, 1.42)
	face.mesh = face_quad
	face.position = Vector3(0, 2.59, 0.704)
	var face_mat := StandardMaterial3D.new()
	face_mat.albedo_texture = load("res://assets/generated/chen_bingheng_face.png")
	face_mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	face_mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	face_mat.cull_mode = BaseMaterial3D.CULL_DISABLED
	face.material_override = face_mat
	add_child(face)

	for x in [-0.82, 0.82]:
		_add_part(Vector3(x, 1.35, 0), Vector3(0.38, 0.78, 0.39), red_mat)
		_add_part(Vector3(x * 1.06, 0.78, 0.03), Vector3(0.39, 0.28, 0.40), blue_mat)
		_add_part(Vector3(x * 0.58, 0.28, 0.02), Vector3(0.40, 0.73, 0.43), blue_mat)

	var emblem := StandardMaterial3D.new()
	emblem.albedo_color = Color(0.025, 0.03, 0.05)
	_add_part(Vector3(0, 1.58, 0.86), Vector3(0.16, 0.25, 0.055), emblem)

func _texture_material(path: String) -> StandardMaterial3D:
	var mat := StandardMaterial3D.new()
	mat.albedo_texture = load(path)
	mat.roughness = 0.68
	return mat

func _add_part(pos: Vector3, size: Vector3, material: Material) -> void:
	var m := MeshInstance3D.new()
	var s := SphereMesh.new()
	s.radius = 0.5
	s.height = 1.0
	m.mesh = s
	m.position = pos
	m.scale = size * 2.0
	m.material_override = material
	add_child(m)

func _build_camera() -> void:
	camera_pivot = Node3D.new()
	camera_pivot.position = Vector3(0, 2.05, 0)
	add_child(camera_pivot)
	camera = Camera3D.new()
	camera.position = Vector3(0, 1.35, 9.4)
	camera.current = true
	camera.fov = 70
	camera_pivot.add_child(camera)

func _build_rope() -> void:
	rope_mesh = MeshInstance3D.new()
	var cylinder := CylinderMesh.new()
	cylinder.top_radius = 0.026
	cylinder.bottom_radius = 0.026
	cylinder.height = 1.0
	rope_mesh.mesh = cylinder
	var mat := StandardMaterial3D.new()
	mat.albedo_color = Color(0.88, 0.96, 1.0)
	mat.roughness = 0.34
	rope_mesh.material_override = mat
	rope_mesh.visible = false
	get_tree().current_scene.add_child(rope_mesh)

func set_move_input(value: Vector2) -> void:
	move_input = value.limit_length(1.0)

func look_drag(delta_pos: Vector2) -> void:
	# Reduced gain plus smoothing prevents tiny swipes from spinning the camera.
	target_yaw -= delta_pos.x * 0.00125
	target_pitch = clamp(target_pitch - delta_pos.y * 0.00105, -0.72, 0.28)

func fire_web() -> void:
	if tether_active:
		release_web()
		return
	var space := get_world_3d().direct_space_state
	var origin := camera.global_position
	var dir := -camera.global_transform.basis.z
	var reach := lerp(34.0, 13.0, rage / 100.0)
	var exclude: Array[RID] = [get_rid()]
	var connected := false
	# Ignore the street/props and search for a real building anchor.
	for attempt in range(8):
		var query := PhysicsRayQueryParameters3D.create(origin, origin + dir * reach)
		query.exclude = exclude
		var hit := space.intersect_ray(query)
		if hit.is_empty():
			break
		var collider := hit.get("collider") as Node
		if collider != null and collider.is_in_group("web_anchors"):
			tether_point = hit.position
			var chest := global_position + Vector3(0, 2.05, 0)
			tether_length = max(4.6, chest.distance_to(tether_point) * 0.92)
			tether_active = true
			swing_rage_timer = 0.0
			connected = true
			break
		if collider is CollisionObject3D:
			exclude.append((collider as CollisionObject3D).get_rid())
		else:
			break
	if not connected:
		status_text = "没勾到可连接的建筑，调整准星再射蛛丝"
		return
	status_text = "蛛丝已挂住建筑：转向摆荡，点‘松开’保留惯性飞出"
	if rage > 50.0 and randf() < 0.5:
		call_deferred("_snap_web")

func release_web() -> void:
	if tether_active:
		tether_active = false
		status_text = "蛛丝释放！利用惯性继续飞行"
	rope_mesh.visible = false

func _snap_web() -> void:
	if tether_active:
		tether_active = false
		status_text = "浪气太高，蛛丝意外断开！"
		rope_mesh.visible = false

func jump() -> void:
	if is_on_floor():
		velocity.y = jump_velocity
		rage = min(100.0, rage + 2.0)
		status_text = "起跳！空中可以射蛛丝"

func boost() -> void:
	var forward := -camera.global_transform.basis.z
	forward.y = 0.0
	velocity += forward.normalized() * 6.0 + Vector3.UP * 1.2
	status_text = "加速冲刺"

func _physics_process(delta: float) -> void:
	camera_yaw = lerp_angle(camera_yaw, target_yaw, min(1.0, 12.0 * delta))
	camera_pitch = lerp(camera_pitch, target_pitch, min(1.0, 12.0 * delta))
	camera_pivot.rotation = Vector3(camera_pitch, camera_yaw, 0)
	var basis := camera_pivot.global_transform.basis
	var forward := -basis.z
	forward.y = 0.0
	forward = forward.normalized()
	var right := basis.x
	right.y = 0.0
	right = right.normalized()
	var direction := (right * move_input.x + forward * -move_input.y).normalized()
	if direction.length() < 0.1:
		var keyboard := Input.get_vector("move_left", "move_right", "move_forward", "move_back")
		direction = (right * keyboard.x + forward * -keyboard.y).normalized()

	if direction.length() > 0.05:
		var target_speed := walk_speed * (1.25 if tether_active else 1.0)
		velocity.x = move_toward(velocity.x, direction.x * target_speed, 17.0 * delta)
		velocity.z = move_toward(velocity.z, direction.z * target_speed, 17.0 * delta)
		if not tether_active:
			rotation.y = lerp_angle(rotation.y, atan2(direction.x, direction.z), 7.0 * delta)
			rage = min(100.0, rage + 0.25 * delta)
	elif not tether_active:
		velocity.x = move_toward(velocity.x, 0.0, 10.0 * delta)
		velocity.z = move_toward(velocity.z, 0.0, 10.0 * delta)
		rage = max(0.0, rage - 1.6 * delta)

	if not is_on_floor():
		velocity.y -= gravity * delta
	elif velocity.y < 0.0:
		velocity.y = 0.0

	if tether_active:
		var chest := global_position + Vector3(0, 2.05, 0)
		var radial_vector := chest - tether_point
		var distance := radial_vector.length()
		if distance > 0.001:
			var radial := radial_vector / distance
			# Steering produces tangent force; gravity and momentum create the swing.
			if direction.length() > 0.05:
				var tangent := direction - radial * direction.dot(radial)
				if tangent.length() > 0.001:
					velocity += tangent.normalized() * swing_acceleration * delta
			# Constrain rope length but preserve tangential momentum.
			if distance > tether_length:
				global_position += radial * (distance - tether_length)
				var outward_speed := velocity.dot(radial)
				if outward_speed > 0.0:
					velocity -= radial * outward_speed
			_update_rope()
		if Vector2(velocity.x, velocity.z).length() > 13.0:
			swing_rage_timer += delta
			if swing_rage_timer >= 1.2:
				rage = min(100.0, rage + 5.0)
				swing_rage_timer = 0.0
		else:
			swing_rage_timer = 0.0
	else:
		rope_mesh.visible = false

	impact_cooldown = max(0.0, impact_cooldown - delta)
	move_and_slide()
	if tether_active and get_slide_collision_count() > 0 and impact_cooldown <= 0.0 and Vector2(velocity.x, velocity.z).length() > 8.0:
		rage = min(100.0, rage + 8.0)
		impact_cooldown = 1.0
		status_text = "撞击建筑！浪气值上升"
	if global_position.y < -12.0:
		global_position = Vector3(0, 3, 12)
		velocity = Vector3.ZERO
		release_web()
		status_text = "回到街道，重新出发"

func _update_rope() -> void:
	var a := global_position + Vector3(0, 2.05, 0)
	var b := tether_point
	var diff := b - a
	if diff.length() < 0.02:
		rope_mesh.visible = false
		return
	rope_mesh.visible = true
	rope_mesh.global_position = (a + b) * 0.5
	rope_mesh.look_at(b, Vector3.UP)
	rope_mesh.rotate_object_local(Vector3.RIGHT, PI / 2.0)
	rope_mesh.scale = Vector3(1.0, diff.length(), 1.0)
