using System.Collections.Generic;
using UnityEngine;

namespace ActionCode.ConfinedCamera
{
    /// <summary>
    /// Creates and edits Rectangular Areas in your Scene to confine the Camera.
    /// </summary>
    /// <remarks>
    /// Use <see cref="CameraPositioner"/> component inside your Camera instance.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class ConfinerCollider : MonoBehaviour
    {
        public List<Rect> Areas = new();

        //public static readonly Vector2 SKIN = Vector2.one * -0.12f;

        private void Reset() => CreateFirstArea();

        public bool IsEmpty() => Areas.Count == 0;

        public bool Contains(Vector3 position)
        {
            foreach (var area in Areas)
            {
                if (area.Contains(position)) return true;
            }

            return false;
        }

        public void AddArea(Vector3 position, Vector2 size)
        {
            var area = new Rect(position, size);
            Areas.Add(area);
        }

        public Rect FindArea(Transform target)
        {
            if (IsEmpty() || target == null) return default;

            foreach (var area in Areas)
            {
                if (area.Contains(target.position))
                    return area;//.Inflate(SKIN);
            }

            // Target is outside from any area
            return FindClosestArea(target.position);//.Inflate(SKIN);
        }

        public Rect FindClosestArea(Vector3 position)
        {
            var closestArea = new Rect();
            var closestDistance = Mathf.Infinity;

            foreach (var area in Areas)
            {
                var closestPosition = area.ClosestPoint(position);
                var distance = Vector3.Distance(position, closestPosition);
                var isClosest = distance < closestDistance;

                if (isClosest)
                {
                    closestArea = area;
                    closestDistance = distance;
                }
            }

            return closestArea;
        }

        public Vector2 GetTopLeftPosition(int index) => new(
            Areas[index].xMin,
            Areas[index].yMax
        );

        public void CreateFirstArea() => AddArea(
            position: new Vector3(-15f, -2f),
            size: new Vector2(30f, 17f)
        );
    }
}