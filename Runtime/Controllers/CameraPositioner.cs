using System;
using UnityEngine;

namespace ActionCode.ConfinedCamera
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class CameraPositioner : MonoBehaviour
    {
        [SerializeField] private Camera camera;
        [SerializeField] private Transform target;
        [SerializeField] private Confiner2DCollider confiner;

        [Header("DEAD ZONE")]
        [SerializeField, Range(0f, 1f), Tooltip("The horizontal Camera deadzone in Viewport Space.")]
        private float horizontalDeadzone = 0.2f;
        [SerializeField, Range(0f, 1f), Tooltip("The vertical Camera deadzone in Viewport Space.")]
        private float verticalDeadzone = 0.1f;

        public Transform Target
        {
            get => target;
            set => target = value;
        }

        public Confiner2DCollider Confiner
        {
            get => confiner;
            set => confiner = value;
        }

        private void Reset() => camera = GetComponent<Camera>();
        private void LateUpdate() => UpdatePosition();

        public Vector2 GetDeadzone() => new(horizontalDeadzone, verticalDeadzone);

        private void UpdatePosition()
        {
            var position = transform.position;

            Follow(ref position);
            Confine(ref position);

            transform.position = position;
        }

        private void Follow(ref Vector3 position)
        {
            if (Target == null) return;
            //TODO: Implement the logic to follow the target based on the deadzone
        }

        private void Confine(ref Vector3 position)
        {
            if (Confiner == null) return;
            //TODO: Implement the logic to confine the camera position based on the given position.
        }

#if UNITY_EDITOR
        private static readonly Color outlineColor = Color.yellow;
        private static readonly Color faceColor = new(
            outlineColor.r,
            outlineColor.g,
            outlineColor.b,
            0.1F
        );

        private void OnDrawGizmosSelected() => DrawDeadzone(camera, GetDeadzone(), Target);

        private static void DrawDeadzone(Camera camera, Vector2 deadzone, Transform target)
        {
            if (camera == null) camera = Camera.main;
            if (camera == null || camera.farClipPlane <= camera.nearClipPlane) return;

            var halfSize = deadzone * 0.5F;
            var min = Vector2.one * 0.5F - halfSize;
            var max = Vector2.one * 0.5F + halfSize;
            var clipPlane = (camera.farClipPlane - camera.nearClipPlane);
            var distance = camera.nearClipPlane + Mathf.Min(0.01F, clipPlane * 0.5f);
            var bottomLeft = camera.ViewportToWorldPoint(new Vector3(min.x, min.y, distance));
            var bottomRight = camera.ViewportToWorldPoint(new Vector3(max.x, min.y, distance));
            var topRight = camera.ViewportToWorldPoint(new Vector3(max.x, max.y, distance));
            var topLeft = camera.ViewportToWorldPoint(new Vector3(min.x, max.y, distance));
            var previousColor = Gizmos.color;
            var previousMatrix = Gizmos.matrix;
            var center = (bottomLeft + topRight) * 0.5F;
            var size = new Vector3(
                (bottomRight - bottomLeft).magnitude,
                (topLeft - bottomLeft).magnitude
            );

            Gizmos.matrix = Matrix4x4.TRS(center, camera.transform.rotation, Vector3.one);
            Gizmos.color = faceColor;
            Gizmos.DrawCube(Vector3.zero, size);

            Gizmos.color = outlineColor;
            Gizmos.matrix = Matrix4x4.identity;
            Gizmos.DrawLine(bottomLeft, bottomRight);
            Gizmos.DrawLine(bottomRight, topRight);
            Gizmos.DrawLine(topRight, topLeft);
            Gizmos.DrawLine(topLeft, bottomLeft);

            if (target)
            {
                var targetViewport = camera.WorldToViewportPoint(target.position);
                if (targetViewport.z > 0F)
                {
                    var clampedPosition = new Vector3(
                        Mathf.Clamp(targetViewport.x, min.x, max.x),
                        Mathf.Clamp(targetViewport.y, min.y, max.y),
                        distance
                    );
                    var markerPosition = camera.ViewportToWorldPoint(clampedPosition);
                    var viewportBottom = camera.ViewportToWorldPoint(new Vector3(0.5F, 0F, distance));
                    var viewportTop = camera.ViewportToWorldPoint(new Vector3(0.5F, 1F, distance));
                    var markerSize = (viewportTop - viewportBottom).magnitude * 0.02F;

                    Gizmos.matrix = Matrix4x4.TRS(markerPosition, camera.transform.rotation, Vector3.one);
                    Gizmos.color = Color.cyan;
                    Gizmos.DrawCube(Vector3.zero, Vector3.one * markerSize);
                }
            }

            Gizmos.matrix = previousMatrix;
            Gizmos.color = previousColor;
        }
#endif
    }
}