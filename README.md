# Confined Camera

* Confined Camera for Unity 2D projects.
* License: **MIT**

## Summary

[...]

## How To Use

### Moving the Camera following a Target

Attach a (CameraPositioner)[/Runtime/Controllers/CameraPositioner.cs] component in the same GameObject your Camera is and set the Target property to the Transform you want the Camera to follow. 
The Camera will move according to the Target's position and the Deadzone.

Edit the Deadzone using the Inspector window. The cyan marker shows the target's nearest position inside the Deadzone.
The Deadzone is centered in the camera viewport. Its horizontal and vertical values are its full width and height as fractions of the viewport. 

The camera moves only when the target is outside this area, by the distance needed to bring it back to the nearest edge. A value of `0` follows the target at the center on that axis, while `1` spans the viewport.

### Confining the Camera Position

Attach a [ConfinerCollider](Runtime/Confiners/ConfinerCollider.cs) component to a GameObject and assign it to the CameraPositioner.

Create, resize, edit or delete Areas using the Scene or the Inspector window. Areas use world-space coordinates.

The camera is confined to the area containing the Target, or the nearest area if the Target is outside all areas. An empty confiner leaves the camera unconstrained.

The viewport is kept within the area when it fits.

When the Target enters a different area, its confined follow position becomes the camera's destination. The camera moves toward that position from its current position at the serialized **Transition Speed**, measured in world units per second; it can temporarily be outside the new area's bounds while moving. The destination is recalculated every frame, so it keeps tracking a moving Target and redirects if the Target enters another area. The initial area is applied immediately. A Transition Speed of zero applies area changes immediately.

## Fitting the Camera to a Height

Call `UpdateDistance` on the `CameraPositioner` instance, passing the desired viewport height in world units. Assign its Camera reference first. The method uses the absolute value of the height; use a finite, nonzero value and a valid perspective Field of View.

Matching the viewport height to an area's height helps prevent vertical camera movement caused by a viewport that is slightly shorter than the area. The viewport width depends on the aspect ratio and may still differ from the area's width.

For a perspective camera, the method calculates the distance using the camera's **vertical** Field of View:

```text
distance = height / (2 * tan(verticalFieldOfView / 2))
```

It sets the camera's world-space Z position to the negative distance, preserving X, Y, and rotation. The method does not use the Target or account for its depth. For an orthographic camera, it sets `orthographicSize` to half the absolute height and does not move the camera.

## Installation

### Using the Package Registry Server

Follow the instructions inside [here](https://cutt.ly/ukvj1c8) and the package **ActionCode-Confined Camera** 
will be available for you to install using the **Package Manager** windows.

### Using the Git URL

You will need a **Git client** installed on your computer with the Path variable already set. 

- Use the **Package Manager** "Add package from git URL..." feature and paste this URL: `https://github.com/HyagoOliveira/ConfinedCamera.git`

- You can also manually modify you `Packages/manifest.json` file and add this line inside `dependencies` attribute: 

```json
"com.actioncode.[package-name]":"https://github.com/HyagoOliveira/ConfinedCamera.git"
```

---

**Hyago Oliveira**

[GitHub](https://github.com/HyagoOliveira) -
[LinkedIn](https://www.linkedin.com/in/hyago-oliveira/) -
<hyagogow@gmail.com>
