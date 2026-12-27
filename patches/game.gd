extends Node3D

const PLAYER_SCRIPT = preload("res://scripts/player.gd")
const UI_SCRIPT = preload("res://scripts/touch_ui.gd")
var player: CharacterBody3D
var city_root: Node3D
var ui: CanvasLayer
var boss: Node3D
var facade_texture: Texture2D
var asphalt_texture: Texture2D
var sidewalk_texture: Texture2D
var rooftop_texture: Texture2D

func _ready() -> void:
	facade_texture = load("res://assets/generated/city_facade.png")
	asphalt_texture = load("res://assets/generated/asphalt.png")
	sidewalk_texture = load("res://assets/generated/sidewalk.png")
	rooftop_texture = load("res://assets/generated/rooftop.png")
	_build_world()
	_build_player()
	_build_boss()
	_build_ui()
	_add_lighting()

func _build_world() -> void:
	city_root = Node3D.new()
	city_root.name = "City"
	add_child(city_root)
	var ground := StaticBody3D.new()
	var plane_mesh := MeshInstance3D.new()
	var plane := PlaneMesh.new()
	plane.size = Vector2(300,300)
	plane_mesh.mesh = plane
	var ground_mat := StandardMaterial3D.new()
	ground_mat.albedo_texture = sidewalk_texture
	ground_mat.uv1_scale = Vector3(18,18,1)
	ground_mat.roughness = 0.96
	plane_mesh.material_override = ground_mat
	ground.add_child(plane_mesh)
	var ground_col := CollisionShape3D.new()
	var ground_shape := BoxShape3D.new()
	ground_shape.size = Vector3(300,0.2,300)
	ground_col.shape = ground_shape
	ground_col.position.y = -0.1
	ground.add_child(ground_col)
	city_root.add_child(ground)

	_add_box(city_root,Vector3(0,0.02,0),Vector3(19,0.05,260),Color.WHITE,false,asphalt_texture)
	_add_box(city_root,Vector3(-12,0.04,0),Vector3(4.5,0.08,260),Color.WHITE,false,sidewalk_texture)
	_add_box(city_root,Vector3(12,0.04,0),Vector3(4.5,0.08,260),Color.WHITE,false,sidewalk_texture)
	_add_box(city_root,Vector3(0,0.075,0),Vector3(0.16,0.025,250),Color(1,.78,.18),false)
	for z in range(-105,111,18):
		_add_box(city_root,Vector3(-4.9,0.075,float(z)),Vector3(.11,.025,7),Color(.88,.89,.88),false)
		_add_box(city_root,Vector3(4.9,0.075,float(z)),Vector3(.11,.025,7),Color(.88,.89,.88),false)
	for z in range(-96,105,32):
		_add_lamp(Vector3(-14.2,0,float(z)))
		_add_lamp(Vector3(14.2,0,float(z)))

	var rng := RandomNumberGenerator.new()
	rng.seed = 20261227
	for x in [-47.0,-32.0,-23.0,23.0,32.0,47.0]:
		for z in range(-112,121,32):
			var h := rng.randf_range(18,52)
			var w := rng.randf_range(9,15)
			var d := rng.randf_range(12,19)
			_add_building(Vector3(x+rng.randf_range(-2.5,2.5),h/2,float(z)+rng.randf_range(-5,5)),Vector3(w,h,d),Color(.9,.94,1))
	_add_building(Vector3(-14,30,-20),Vector3(14,60,16),Color(.9,.95,1))
	_add_building(Vector3(15,38,-52),Vector3(16,76,18),Color(.9,.95,1))
	_add_building(Vector3(-15,24,34),Vector3(14,48,17),Color(1,.94,.85))
	_add_building(Vector3(0,43,-96),Vector3(22,86,20),Color(.92,.96,1))

func _add_box(parent: Node3D,pos: Vector3,size: Vector3,color: Color,collision := true,texture: Texture2D = null) -> StaticBody3D:
	var body := StaticBody3D.new()
	body.position = pos
	var mi := MeshInstance3D.new()
	var bm := BoxMesh.new()
	bm.size = size
	mi.mesh = bm
	var mat := StandardMaterial3D.new()
	mat.albedo_color = color
	mat.roughness = .82
	if texture != null:
		mat.albedo_texture = texture
		mat.uv1_scale = Vector3(max(1,size.x/14),max(1,size.y/22),max(1,size.z/14))
	mi.material_override = mat
	body.add_child(mi)
	if collision:
		var cs := CollisionShape3D.new()
		var bs := BoxShape3D.new()
		bs.size = size
		cs.shape = bs
		body.add_child(cs)
	parent.add_child(body)
	return body

func _add_building(pos: Vector3,size: Vector3,tint: Color) -> void:
	var body := _add_box(city_root,pos,size,tint,true,facade_texture)
	body.name = "WebAnchorBuilding"
	body.add_to_group("web_anchors")
	var roof := MeshInstance3D.new()
	var roof_mesh := BoxMesh.new()
	roof_mesh.size = Vector3(size.x*1.04,.55,size.z*1.04)
	roof.mesh = roof_mesh
	roof.position.y = size.y*.5+.28
	var roof_mat := StandardMaterial3D.new()
	roof_mat.albedo_texture = rooftop_texture
	roof_mat.uv1_scale = Vector3(2,2,1)
	roof.material_override = roof_mat
	body.add_child(roof)
	var rng := RandomNumberGenerator.new()
	rng.seed = int(abs(pos.x*97+pos.z*31))+2026
	for i in range(2):
		var unit := MeshInstance3D.new()
		var bm := BoxMesh.new()
		bm.size = Vector3(rng.randf_range(1.4,2.6),rng.randf_range(1,2.4),rng.randf_range(1.4,2.6))
		unit.mesh = bm
		unit.position = Vector3(rng.randf_range(-size.x*.25,size.x*.25),size.y*.5+bm.size.y*.5+.55,rng.randf_range(-size.z*.25,size.z*.25))
		var m := StandardMaterial3D.new()
		m.albedo_color = Color(.34,.4,.47)
		unit.material_override = m
		body.add_child(unit)

func _add_lamp(pos: Vector3) -> void:
	var pole := MeshInstance3D.new()
	var pm := CylinderMesh.new()
	pm.top_radius=.07
	pm.bottom_radius=.10
	pm.height=6.2
	pole.mesh=pm
	pole.position=pos+Vector3(0,3.1,0)
	var metal := StandardMaterial3D.new()
	metal.albedo_color=Color(.12,.15,.19)
	metal.metallic=.58
	pole.material_override=metal
	city_root.add_child(pole)
	var arm := MeshInstance3D.new()
	var am := BoxMesh.new()
	am.size=Vector3(1.5,.08,.08)
	arm.mesh=am
	arm.position=pos+Vector3(.72,5.95,0)
	arm.material_override=metal
	city_root.add_child(arm)
	var bulb := MeshInstance3D.new()
	var bm := SphereMesh.new()
	bm.radius=.22
	bm.height=.44
	bulb.mesh=bm
	bulb.position=pos+Vector3(1.42,5.82,0)
	var glow := StandardMaterial3D.new()
	glow.albedo_color=Color(1,.86,.62)
	glow.emission_enabled=true
	glow.emission=Color(1,.72,.36)
	glow.emission_energy_multiplier=1.1
	bulb.material_override=glow
	city_root.add_child(bulb)

func _build_player() -> void:
	player=CharacterBody3D.new()
	player.name="ChenBingheng"
	player.set_script(PLAYER_SCRIPT)
	player.position=Vector3(0,2,12)
	add_child(player)

func _build_boss() -> void:
	boss=Node3D.new()
	boss.name="CXYTerminator"
	boss.position=Vector3(0,1,-82)
	add_child(boss)
	_make_boss(boss)

func _make_boss(root: Node3D) -> void:
	_add_sphere(root,Vector3(0,1.25,0),Vector3(.95,1.05,.62),Color(.12,.16,.2))
	_add_sphere(root,Vector3(0,1,0.12),Vector3(.85,.72,.58),Color(.88,.48,.35))
	_add_sphere(root,Vector3(0,2.65,0),Vector3(.72,.78,.68),Color(.82,.6,.48))
	for x in [-.72,.72]:
		_add_sphere(root,Vector3(x,1.35,0),Vector3(.34,.78,.34),Color(.12,.16,.2))
		_add_sphere(root,Vector3(x*.55,.28,0),Vector3(.34,.72,.38),Color(.04,.08,.16))
	for x in [-.24,.24]:
		_add_sphere(root,Vector3(x,2.72,.58),Vector3(.09,.11,.05),Color(.04,.04,.04))

func _add_sphere(parent: Node3D,pos: Vector3,scale_v: Vector3,color: Color) -> void:
	var mi := MeshInstance3D.new()
	var sm := SphereMesh.new()
	sm.radius=.5
	sm.height=1
	mi.mesh=sm
	mi.position=pos
	mi.scale=scale_v*2
	var mat := StandardMaterial3D.new()
	mat.albedo_color=color
	mat.roughness=.72
	mi.material_override=mat
	parent.add_child(mi)

func _build_ui() -> void:
	ui=CanvasLayer.new()
	ui.set_script(UI_SCRIPT)
	ui.player_path=NodePath("../ChenBingheng")
	add_child(ui)

func _add_lighting() -> void:
	var sun := DirectionalLight3D.new()
	sun.rotation_degrees=Vector3(-48,-32,0)
	sun.light_energy=1.35
	sun.shadow_enabled=true
	sun.directional_shadow_mode=DirectionalLight3D.SHADOW_PARALLEL_4_SPLITS
	sun.directional_shadow_max_distance=145
	sun.shadow_bias=.045
	sun.shadow_normal_bias=1.1
	add_child(sun)
	var env := WorldEnvironment.new()
	var e := Environment.new()
	e.background_mode=Environment.BG_SKY
	var sky := Sky.new()
	var sky_mat := ProceduralSkyMaterial.new()
	sky_mat.sky_top_color=Color(.1,.27,.52)
	sky_mat.sky_horizon_color=Color(.72,.82,.91)
	sky_mat.ground_bottom_color=Color(.1,.12,.15)
	sky_mat.ground_horizon_color=Color(.52,.59,.66)
	sky.sky_material=sky_mat
	e.sky=sky
	e.ambient_light_source=Environment.AMBIENT_SOURCE_SKY
	e.ambient_light_energy=.72
	e.tonemap_mode=Environment.TONE_MAPPER_FILMIC
	e.fog_enabled=true
	e.fog_light_color=Color(.55,.67,.78)
	e.fog_density=.0018
	e.glow_enabled=true
	e.glow_intensity=.28
	env.environment=e
	add_child(env)

func _process(_delta: float) -> void:
	if player and boss:
		boss.look_at(Vector3(player.global_position.x,boss.global_position.y,player.global_position.z),Vector3.UP)
