# 胖蛛侠 — Unity 重制版

This is a clean Unity rebuild track. The previous Godot project remains on `main`; this work lives on `unity-rebuild`.

## Editor
- Unity 6.7 LTS (6000.7.0f1)
- URP, Input System, Cinemachine, Animation Rigging
- Android Build Support (SDK/NDK + OpenJDK)

Open the `UnityProject` folder from Unity Hub.

## Current foundation
- Runtime-generated street blockout and web-anchor buildings
- Rigidbody player movement and a first-pass web tether/swing controller
- Free-look follow camera with a 4.5 second idle recenter
- Multi-touch separation: left joystick owns only its finger; right-side drag owns camera only; action buttons trigger once on touch-down

## Important current limitation
The current scene is a playable engineering blockout, not final art. The player is a temporary capsule and the city is procedural geometry. The next production pass must import a properly modeled Chen Bingheng character, licensed building/prop assets, PBR materials, animation clips, and authored city modules. No third-party copyrighted game assets are included.

## Android build
Use Unity Hub to install Android Build Support. The GitHub Actions workflow requires a Unity Personal license configured as GitHub Actions secrets as described by GameCI. Do not put Unity credentials in the repository.
