using UnityEngine;

namespace ActionCode.ConfinedCamera
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class CameraPositioner : MonoBehaviour
    {
        [SerializeField] private Camera camera;
        [SerializeField] private Transform target;
        [SerializeField] private ConfinerCollider confiner;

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

        public ConfinerCollider Confiner
        {
            get => confiner;
            set => confiner = value;
        }

        public Camera Camera => camera;

        private void Reset() => camera = GetComponent<Camera>();
        private void LateUpdate() => UpdatePosition();

#if UNITY_EDITOR
        public event System.Action OnGUIRepainted;

        private void OnGUI()
        {
            if (Event.current.type == EventType.Repaint) OnGUIRepainted?.Invoke();
        }
#endif

        public Vector2 GetDeadzone() => new(horizontalDeadzone, verticalDeadzone);

        private void UpdatePosition()
        {
            var isValid = Application.IsPlaying(gameObject) && Camera && Target;
            if (!isValid) return;

            var position = transform.position;

            Follow(ref position);
            Confine(ref position);

            transform.position = position;
        }

        private void Follow(ref Vector3 position)
        {
            // Pixel-perfect rendering can offset the view matrix without moving the camera transform.
            var viewOffset = Camera.cameraToWorldMatrix.MultiplyPoint3x4(Vector3.zero) - Camera.transform.position;
            var targetViewport = Camera.WorldToViewportPoint(Target.position + viewOffset);
            var clampedViewport = targetViewport;
            var halfDeadzone = GetDeadzone() * 0.5f;

            clampedViewport.x = Mathf.Clamp(targetViewport.x, 0.5f - halfDeadzone.x, 0.5f + halfDeadzone.x);
            clampedViewport.y = Mathf.Clamp(targetViewport.y, 0.5f - halfDeadzone.y, 0.5f + halfDeadzone.y);

            if (clampedViewport.x == targetViewport.x && clampedViewport.y == targetViewport.y) return;

            position += Camera.ViewportToWorldPoint(targetViewport) - Camera.ViewportToWorldPoint(clampedViewport);
        }

        private void Confine(ref Vector3 position)
        {
            if (Confiner == null) return;
            //TODO: Implement the logic to confine the camera position based on the given position.
        }
    }
}