using UnityEditor;
using UnityEngine;

namespace ActionCode.ConfinedCamera.Editor
{
    [CustomEditor(typeof(CameraPositioner))]
    public sealed class CameraPositionerEditor : UnityEditor.Editor
    {
        private CameraPositioner positioner;

        private void OnEnable()
        {
            positioner = (CameraPositioner)target;
            positioner.OnGUIRepainted += HandleGUIRepainted;
        }

        private void OnDisable() => positioner.OnGUIRepainted -= HandleGUIRepainted;

        private void HandleGUIRepainted()
        {
            if (!Selection.Contains(positioner.gameObject)) return;

            var camera = positioner.Camera;
            if (camera == null) camera = Camera.main;
            DrawDeadzone(camera, positioner.GetDeadzone(), positioner.Target);
        }

        private static void DrawDeadzone(Camera camera, Vector2 deadzone, Transform target)
        {
            if (camera == null || !camera.enabled) return;

            const float border = 1F;

            var cameraRect = camera.rect;
            var previousColor = GUI.color;
            var halfSize = deadzone * 0.5F;
            var viewport = new Rect(
                cameraRect.x * Screen.width,
                (1F - cameraRect.yMax) * Screen.height,
                cameraRect.width * Screen.width,
                cameraRect.height * Screen.height
            );
            var min = Vector2.one * 0.5F - halfSize;
            var max = Vector2.one * 0.5F + halfSize;
            var area = new Rect(
                viewport.x + min.x * viewport.width,
                viewport.y + (1F - max.y) * viewport.height,
                deadzone.x * viewport.width,
                deadzone.y * viewport.height
            );

            GUI.color = new Color(1F, 1F, 0F, 0.1F);
            GUI.DrawTexture(area, Texture2D.whiteTexture);

            GUI.color = Color.yellow;
            GUI.DrawTexture(new Rect(area.xMin, area.yMin, area.width, border), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(area.xMin, area.yMax - border, area.width, border), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(area.xMin, area.yMin, border, area.height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(area.xMax - border, area.yMin, border, area.height), Texture2D.whiteTexture);

            if (target != null)
            {
                var targetViewport = camera.WorldToViewportPoint(target.position);
                if (targetViewport.z > 0F)
                {
                    var x = Mathf.Clamp(targetViewport.x, min.x, max.x);
                    var y = Mathf.Clamp(targetViewport.y, min.y, max.y);
                    var markerSize = viewport.height * 0.02F;
                    var marker = new Rect(
                        viewport.x + x * viewport.width - markerSize * 0.5F,
                        viewport.y + (1F - y) * viewport.height - markerSize * 0.5F,
                        markerSize,
                        markerSize
                    );
                    GUI.color = Color.cyan;
                    GUI.DrawTexture(marker, Texture2D.whiteTexture);
                }
            }

            GUI.color = previousColor;
        }
    }
}