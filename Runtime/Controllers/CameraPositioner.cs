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
        [SerializeField, Min(0f), Tooltip("The transition speed when moving between areas.")]
        private float transitionSpeed = 10f;

        [Header("DEAD ZONE")]
        [SerializeField, Range(0f, 1f), Tooltip("The horizontal Camera deadzone in Viewport Space.")]
        private float horizontalDeadzone = 0.2f;
        [SerializeField, Range(0f, 1f), Tooltip("The vertical Camera deadzone in Viewport Space.")]
        private float verticalDeadzone = 0.1f;

        public bool IsAreaTransition { get; private set; }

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

        public float TransitionSpeed
        {
            get => transitionSpeed;
            set => transitionSpeed = Mathf.Max(0f, value);
        }

        private Rect previousArea;
        private bool hasPreviousArea;
        private Transform previousTarget;
        private ConfinerCollider previousConfiner;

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

        /// <summary>
        /// Updates the distance to fit the specified screen height.
        /// </summary>
        /// <remarks>
        /// Orthographic cameras use the absolute screen height as their orthographic size;
        /// perspective cameras are positioned along the negative Z-axis.
        /// </remarks>
        /// <param name="screenHeight">The absolute screen height used to calculate the camera distance or orthographic size.</param>
        public void UpdateDistance(float screenHeight)
        {
            if (Camera.orthographic)
            {
                var halfHeight = screenHeight * 0.5f;
                Camera.orthographicSize = halfHeight;
                return;
            }

            var fieldOfView = Camera.fieldOfView;
            var distance = screenHeight / (2f * Mathf.Tan(fieldOfView * Mathf.Deg2Rad * 0.5f));
            var position = transform.position;

            position.z = -distance;
            transform.position = position;
        }

        private void UpdatePosition()
        {
            var isValid = Application.IsPlaying(gameObject) && Camera && Target;
            if (!isValid) return;

            var position = transform.position;
            Follow(ref position);

            if (Confiner == null || Confiner.IsEmpty())
            {
                ResetAreaTransition();
                transform.position = position;
                return;
            }

            var area = Confiner.FindArea(Target.position);
            var hasChangedContext = Confiner != previousConfiner || Target != previousTarget;
            if (!hasPreviousArea || hasChangedContext)
            {
                previousConfiner = Confiner;
                previousTarget = Target;
                previousArea = area;
                hasPreviousArea = true;
                IsAreaTransition = false;
            }
            else if (area != previousArea)
            {
                previousArea = area;
                IsAreaTransition = true;
            }

            Confine(ref position, area);
            if (IsAreaTransition && transitionSpeed > 0f)
            {
                var destination = position;
                position = Vector3.MoveTowards(transform.position, destination, transitionSpeed * Time.deltaTime);
                IsAreaTransition = position != destination;
            }
            else
            {
                IsAreaTransition = false;
            }

            transform.position = position;
        }

        private void ResetAreaTransition()
        {
            previousArea = default;
            previousConfiner = null;
            previousTarget = null;
            hasPreviousArea = false;
            IsAreaTransition = false;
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

        private void Confine(ref Vector3 position, Rect area)
        {
            var viewOrigin = Camera.cameraToWorldMatrix.MultiplyPoint3x4(Vector3.zero);
            var viewOffset = viewOrigin - Camera.transform.position;
            var targetRelativeToView = Target.position + viewOffset + Camera.transform.position - position;
            var depth = Camera.WorldToViewportPoint(targetRelativeToView).z;
            var minOffset = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            var maxOffset = new Vector2(float.NegativeInfinity, float.NegativeInfinity);

            for (var i = 0; i < 4; i++)
            {
                var corner = new Vector3(i % 2, i / 2, depth);
                var offset = (Vector2)(Camera.ViewportToWorldPoint(corner) - viewOrigin);
                minOffset = Vector2.Min(minOffset, offset);
                maxOffset = Vector2.Max(maxOffset, offset);
            }

            var minX = area.xMin - minOffset.x;
            var maxX = area.xMax - maxOffset.x;
            var minY = area.yMin - minOffset.y;
            var maxY = area.yMax - maxOffset.y;

            position.x = minX > maxX ? (minX + maxX) * 0.5f : Mathf.Clamp(position.x, minX, maxX);
            position.y = minY > maxY ? (minY + maxY) * 0.5f : Mathf.Clamp(position.y, minY, maxY);
        }
    }
}