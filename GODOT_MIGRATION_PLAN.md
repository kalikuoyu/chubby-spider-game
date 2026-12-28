# 胖蛛侠 Godot 4 迁移计划

状态：迁移规划阶段（尚未完成 Godot 工程导入、运行或 Android APK 验证）。

## 分支策略
- `godot-rebuild`：Godot 4 正式迁移分支。
- `unity-rebuild`：保留 Unity 6000.7.0f1 工程作为只读参考和备份。
- `main`：保留原有项目基线，不在迁移初期覆盖。

## 现有工程审查结论
- Unity 工程主要由 RuntimeBootstrap、SpiderMotor、FollowCamera、TouchHUD、CombatDirector、ChenBinghengCharacter、ChenBinghengAnimation、CityStreetLife 等脚本组成。
- Unity 工程使用 Unity 6000.7.0f1、URP 17.7.0、Input System 1.14.2；目前是程序化几何体原型，不是最终高精度资产。
- 仓库已有早期 Godot GDScript 草稿：patches/game.gd、patches/player.gd、patches/touch_ui.gd。
- 这些草稿引用 res://assets/generated/ 下的多张贴图，但仓库树中没有对应的完整 Godot 工程目录、project.godot、场景文件和这些贴图；不能直接当作可打开的 Godot 项目。
- 仓库中的旧 Android ZIP 仅作为历史产物，未经本次审查验证，不作为迁移基线。
- Unity README 明确记载 Unity V1.0 尚未经过 Editor 编译、Android 真机测试和 APK 发布验收。

## Godot 目标基线
- 采用当前稳定版 Godot 4.x（优先 Godot 4.8 稳定版），全程使用 GDScript；不采用 C#，避免 Android 编辑器不支持 C# 的限制。
- 优先 Mobile 渲染器；开发期保留 Forward+ 兼容测试选项。
- 手机开发路线：Godot Android Editor 可在 Android 设备上创建、编辑、运行和导出 2D/3D 项目；编辑器界面仍偏桌面操作，触屏体验有限。
- Android 导出优先使用预置 APK 模板；如未来需要 Gradle、自定义 Android 插件或 AAB，再安装 GABE 配套构建环境。非 Gradle APK 导出不要求安装完整 Android SDK/JDK。
- 横屏 Android，第三人称视角，左侧虚拟摇杆移动，右侧独立拖动视角；按钮采用按下/松开状态，不做常驻切换。
- 先建立可导入、可运行的最小项目，再逐项迁移游戏系统。
- 项目结构建议：
  - project.godot
  - scenes/main.tscn、scenes/player.tscn、scenes/boss_cxy.tscn
  - scripts/game.gd、scripts/player_controller.gd、scripts/web_swing.gd、scripts/touch_hud.gd、scripts/combat_director.gd、scripts/camera_rig.gd
  - assets/characters/、assets/city/、assets/ui/、assets/audio/
  - docs/

## 迁移顺序与验收
1. 工程骨架：project.godot、主场景、输入映射、Android 横屏配置；检查 Godot 导入与启动。
2. 玩家控制：CharacterBody3D、移动/跳跃、相机跟随、双指触控分区；确认摇杆手指不会误转镜头。
3. 蛛丝系统：建筑锚点射线检测、绳长约束、摆荡惯性、蛛丝显示、收放/释放。
4. 浪气值：0–100；超过 50% 时射出蛛丝有 50% 意外断开概率；状态提示和 HUD 同步。
5. 角色：陈柄亨先使用程序化占位模型，脸部继续保留用户提供的贴图占位方案；之后再替换正式模型与骨骼动画。
6. 城市：先做可玩街区、可摆荡建筑锚点、道路与碰撞；再逐步增加立面材质、窗户、车辆、路灯和远景。
7. Boss：陈彦宇——CXY终结者，两阶段战斗、技能预警、蛛丝干扰、玩家闪避与胜利流程。
8. 菜单与设置：主菜单、暂停、灵敏度、画质/阴影设置。
9. Android：手机端实际运行、触控回归、帧率/发热检查、APK 导出与安装验证。

## 当前明确不做的事
- 不删除或覆盖 Unity 工程。
- 不声称源码已通过 Godot 运行或 APK 构建，直到实际执行验证。
- 不把程序化占位模型描述为高精度模型。
- 不把用户尚未重新提供或导入的脸部贴图假定为已存在于仓库。
