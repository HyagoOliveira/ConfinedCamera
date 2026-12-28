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
        [SerializeField, Tooltip("The transition speed when moving between areas."), Min(MIN_TRANSITION_SPEED)]
        private float transitionSpeed = 10f;

        [Header("DEAD ZONE")]
        [SerializeField, Range(0f, 1f), Tooltip("The horizontal Camera deadzone in Viewport Space.")]
        private float horizontalDeadzone = 0.2f;
        [SerializeField, Range(0f, 1f), Tooltip("The vertical Camera deadzone in Viewport Space.")]
        private float verticalDeadzone = 0.1f;

        public bool IsShaking { get; private set; }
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
            set => transitionSpeed = Mathf.Max(MIN_TRANSITION_SPEED, value);
        }

        private float shakeTime;
        private short shakeDirection;
        private Rect? previousArea;
        private Vector2 shakeStrength;
        private Vector3 initialPosition;
        private Vector3 nextAreaPosition;

        public const float MIN_TRANSITION_SPEED = 1f;

        private void Reset() => camera = GetComponent<Camera>();
        private void OnEnable() => SubscribeEvents();
        private void LateUpdate() => UpdatePosition();
        private void OnDisable() => UnsubscribeEvents();

        public void StartShaking(Vector2 strength, float time)
        {
            shakeTime = time;
            shakeDirection = 1;
            shakeStrength = strength;
            IsShaking = shakeTime > 0f;
        }

        public void StopShaking() => StartShaking(Vector2.zero, 0f);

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

            initialPosition = transform.position;
            var position = initialPosition;

            if (IsAreaTransition) UpdateAreaTransition(ref position);
            else
            {
                Follow(ref position);
                Confine(ref position);
                Shake(ref position);
            }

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

        private void Shake(ref Vector3 position)
        {
            if (!IsShaking) return;

            var isPaused = Time.timeScale < 0.001f;
            if (isPaused) return;

            shakeTime -= Time.deltaTime;
            if (shakeTime <= 0f)
            {
                StopShaking();
                return;
            }

            var isShakeFrame = (Time.frameCount % 4) == 0;
            if (isShakeFrame)
            {
                position.x += shakeDirection * shakeStrength.x;
                position.y += shakeDirection * shakeStrength.y;
                shakeDirection *= -1;
            }
        }

        private void Confine(ref Vector3 position)
        {
            if (Confiner == null || Confiner.IsEmpty()) return;

            var area = Confiner.FindArea(Target.position);
            var isNewArea = previousArea.HasValue && area != previousArea;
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

            if (isNewArea && !IsAreaTransition)
            {
                StartAreaTransition(position);
                position = initialPosition;
            }
            previousArea = area;
        }

        private void StartAreaTransition(Vector3 nextPosition)
        {
            IsAreaTransition = true;
            nextAreaPosition = nextPosition;
        }

        private void UpdateAreaTransition(ref Vector3 position)
        {
            var speed = TransitionSpeed * Time.deltaTime;
            position = Vector3.MoveTowards(
                transform.position,
                nextAreaPosition,
                speed
            );

            var distance = Vector3.Distance(position, nextAreaPosition);
            var hasFinished = distance < 0.001f;
            if (hasFinished) StopAreaTransition();
        }

        private void StopAreaTransition()
        {
            IsAreaTransition = false;
            nextAreaPosition = default;
        }

        private void SubscribeEvents() => ShakeGenerator.OnShaked += StartShaking;
        private void UnsubscribeEvents() => ShakeGenerator.OnShaked -= StartShaking;

#if UNITY_EDITOR
        public event System.Action OnGUIRepainted;

        private void OnGUI()
        {
            if (Event.current.type == EventType.Repaint) OnGUIRepainted?.Invoke();
        }
#endif
    }
}