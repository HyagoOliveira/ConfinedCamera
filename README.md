# Confined Camera

* Confined Camera for Unity 2D projects.
* License: **MIT**

## Summary

A 2D camera controller for following a target, confining the camera into areas and applying shake effects.

For projects that need only these 2D behaviors, it offers a simpler, more direct setup than Cinemachine.

## How To Use

### Moving the Camera following a Target

Attach a [CameraPositioner](Runtime/Controllers/CameraPositioner.cs) component to the same GameObject as the Camera and assign the Transform to follow to **Target** using the Inspector or by code.

Set the **Deadzone** in the Inspector. It is centered in the camera viewport; horizontal and vertical values are the full width and height as fractions of the viewport. The cyan marker shows the target's nearest position inside the deadzone.

The camera moves only when the target is outside the deadzone, by the distance needed to bring it back to the nearest edge. A value of `0` follows the target at the center on that axis, while `1` spans the viewport.

### Confining the Camera Position

Add a [ConfinerCollider](Runtime/Confiners/ConfinerCollider.cs) to other GameObject in the Scene and assign it to the CameraPositioner's **Confiner** field using the Inspector or by code.

Create and edit the rectangular Areas in the Scene or Inspector. Areas use world-space coordinates. The camera uses the first area containing the Target or the nearest area when the Target is outside all areas. An empty confiner leaves the camera unconstrained.

The viewport is kept within an area when it fits. If the area is smaller than the viewport, the camera is centered on that axis, so the viewport extends beyond the area.

When the Target enters another area, the camera transitions toward the confined follow position at **Transition Speed** in world units per second. The initial area's position is applied immediately. The destination is fixed when the transition starts; if the Target moves into another area during the transition, that area is handled after the current transition finishes. The camera follows and confines the Target normally when no area transition is active.

### Camera Shake

The camera must have a valid **Target** and Camera reference for its position update (including shake) to run. Start a shake directly through `CameraPositioner`:

```csharp
cameraPositioner.StartShaking(strength: new Vector2(0.15f, 0.05f), time: 0.5f);
```

`strength` is a per-pulse position offset in world units (`x` and `y`); it is not a guaranteed maximum amplitude. `time` is the duration in seconds. Starting another shake replaces the current shake parameters; use `StopShaking()` to stop it.

Alternatively, add a [ShakeGenerator](Runtime/Controllers/ShakeGenerator.cs) to a GameObject and set **Strength** and **Time** in the Inspector. It triggers once when enabled and broadcasts the shake to the `CameraPositioner`. During an area transition, shake updates are paused. The shake also pauses when `Time.timeScale` is zero (game is paused).

## Fitting the Camera to a Height

Matching the viewport height to an area's height helps avoid vertical camera movement caused by a viewport that is slightly shorter than the area. The viewport width depends on the aspect ratio and may still differ from the area's width.

Call  `CameraPositioner.UpdateDistance()`, passing a height in world units. For a perspective camera, the method calculates the distance using the camera's **vertical** Field of View:

```text
distance = height / (2 * tan(verticalFieldOfView / 2))
```

It sets the camera's world-space Z position to the negative distance, preserving X, Y, and rotation. The method does not use the Target or account for its depth. For an orthographic camera, it sets `orthographicSize` to half the supplied height and does not move the camera.

## Installation

### Using the Package Registry Server

Follow the instructions [here](https://cutt.ly/ukvj1c8) to make **ActionCode-Confined Camera** available in the Unity Package Manager.

### Using the Git URL

You need Git installed and available in your system PATH.

- In Package Manager, select **Add package from git URL...** and enter `https://github.com/HyagoOliveira/ConfinedCamera.git`.

- Alternatively, add this dependency to the `dependencies` object in `Packages/manifest.json`:

```json
"com.actioncode.confined-camera": "https://github.com/HyagoOliveira/ConfinedCamera.git"
```

---

**Hyago Oliveira**

[GitHub](https://github.com/HyagoOliveira) -
[LinkedIn](https://www.linkedin.com/in/hyago-oliveira/) -
<hyagogow@gmail.com>
