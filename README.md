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
