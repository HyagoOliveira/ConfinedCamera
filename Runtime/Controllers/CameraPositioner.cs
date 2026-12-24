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
        [SerializeField] private Confiner2D confiner;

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

        public Confiner2D Confiner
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
            if (!Application.IsPlaying(gameObject) || Target == null) return;

            var position = transform.position;

            Follow(ref position);
            Confine(ref position);

            transform.position = position;
        }

        private void Follow(ref Vector3 position)
        {
            //TODO: Implement the logic to follow the target based on the deadzone
        }

        private void Confine(ref Vector3 position)
        {
            if (Confiner == null) return;
            //TODO: Implement the logic to confine the camera position based on the given position.
        }
    }
}