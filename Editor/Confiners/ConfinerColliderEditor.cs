using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace ActionCode.ConfinedCamera.Editor
{
    [CustomEditor(typeof(ConfinerCollider))]
    public sealed class ConfinerColliderEditor : UnityEditor.Editor
    {
        private Rect SelectedArea
        {
            get => confiner.Areas[selectedAreaIndex];
            set => confiner.Areas[selectedAreaIndex] = value;
        }

        private GUIStyle sceneLabelStyle;
        private int selectedAreaIndex = -1;
        private bool clampCurrentAreaToInt = true;
        private ConfinerCollider confiner;
        private BoxBoundsHandle currentAreaHandle;

        private static readonly Vector2 sceneButtonSize = Vector2.one * 2F;
        private static readonly Color createButtonColor = Color.green * 1.8F;
        private static readonly Color deleteButtonColor = Color.red * 0.9F;
        private static readonly Color areaOutlineColor = new(0.1568628F, 0.9411765F, 0.1490196F);
        private static readonly Color areaFaceColor = areaOutlineColor * 0.16F;

        private void OnEnable()
        {
            Undo.undoRedoPerformed += HandleUndoRedoPerformed;

            confiner = (ConfinerCollider)target;
            currentAreaHandle = CreateAreaHandle();

            InitializeGUIStyles();
            EnsureValidSelection();
        }

        private void OnDisable() => Undo.undoRedoPerformed -= HandleUndoRedoPerformed;

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            EnsureValidSelection();
            EditorGUILayout.Space();

            if (confiner.IsEmpty()) DrawCreateFirstAreaButton();
            else DrawSelectedAreaGUI();
        }

        private void OnSceneGUI()
        {
            EnsureValidSelection();
            if (confiner.IsEmpty()) return;

            var lastHandlesColor = Handles.color;

            DrawAreas();
            if (HasSelectedArea())
            {
                HandleCurrentArea();
                DrawCurrentAreaCreateButtons();
                DrawCurrentAreaDeleteButton();
            }

            Handles.color = lastHandlesColor;
        }

        private bool HasSelectedArea() => selectedAreaIndex > -1 && selectedAreaIndex < confiner.Areas.Count;

        private void EnsureValidSelection() => selectedAreaIndex = confiner.IsEmpty() ?
            -1 :
            Mathf.Clamp(selectedAreaIndex, 0, confiner.Areas.Count - 1);

        private void HandleUndoRedoPerformed()
        {
            EnsureValidSelection();
            Repaint();
            SceneView.RepaintAll();
        }

        private void InitializeGUIStyles()
        {
            sceneLabelStyle = new GUIStyle()
            {
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.LowerLeft,
                fontSize = 32
            };
            sceneLabelStyle.normal.textColor = areaOutlineColor * 2F;
        }

        private void DrawCreateFirstAreaButton()
        {
            if (GUILayout.Button("Create First Area")) CreateFirstArea();
        }

        private void CreateFirstArea()
        {
            Undo.RecordObject(confiner, "Create Area");
            confiner.CreateFirstArea();
            selectedAreaIndex = 0;
            UpdateEditorGUI();
        }

        private void DrawSelectedAreaGUI()
        {
            if (confiner.IsEmpty() || !HasSelectedArea()) return;

            EditorGUILayout.BeginVertical(GUI.skin.box);
            clampCurrentAreaToInt = EditorGUILayout.Toggle("Use Integers", clampCurrentAreaToInt);

            EditorGUI.BeginChangeCheck();
            var area = DrawSelectedAreaField();
            var hasChanges = EditorGUI.EndChangeCheck();

            if (hasChanges) SetSelectedArea(area);

            EditorGUILayout.EndVertical();
        }

        private Rect DrawSelectedAreaField()
        {
            const string label = "Selected Area";
            return clampCurrentAreaToInt ?
                EditorGUILayout.RectIntField(label, SelectedArea.ToRectInt()).ToRect() :
                EditorGUILayout.RectField(label, SelectedArea);
        }

        private void DrawAreas()
        {
            Handles.color = areaOutlineColor;

            for (var i = 0; i < confiner.Areas.Count; i++)
            {
                var identifier = $" {i}";
                var area = confiner.Areas[i];

                Handles.Label(area.BottomLeft(), identifier, sceneLabelStyle);

                var hasSelectedArea = SceneButton.RectButton(area);
                if (hasSelectedArea)
                {
                    selectedAreaIndex = i;
                    Repaint();
                }
            }
        }

        private void HandleCurrentArea()
        {
            currentAreaHandle.center = SelectedArea.center;
            currentAreaHandle.size = SelectedArea.size;

            EditorGUI.BeginChangeCheck();
            currentAreaHandle.DrawHandle();
            var hasChanges = EditorGUI.EndChangeCheck();

            if (hasChanges)
            {
                var area = new Rect()
                {
                    size = currentAreaHandle.size,
                    center = currentAreaHandle.center
                };
                SetSelectedArea(clampCurrentAreaToInt ? SnapChangedEdges(area, SelectedArea) : area);
            }

            Handles.DrawSolidRectangleWithOutline(SelectedArea, areaFaceColor, areaOutlineColor);
        }

        private void SetSelectedArea(Rect area)
        {
            if (SelectedArea.Equals(area)) return;

            Undo.RecordObject(confiner, "Edit Area");
            SelectedArea = area;
            UpdateEditorGUI();
        }

        private static BoxBoundsHandle CreateAreaHandle() => new()
        {
            axes = PrimitiveBoundsHandle.Axes.X | PrimitiveBoundsHandle.Axes.Y,
            midpointHandleSizeFunction = position => PrimitiveBoundsHandle.DefaultMidpointHandleSizeFunction(position) * 3F
        };

        private static Rect SnapChangedEdges(Rect area, Rect previousArea)
        {
            var horizontal = SnapChangedEdges(area.xMin, area.xMax, previousArea.xMin, previousArea.xMax);
            var vertical = SnapChangedEdges(area.yMin, area.yMax, previousArea.yMin, previousArea.yMax);
            return Rect.MinMaxRect(horizontal.x, vertical.x, horizontal.y, vertical.y);
        }

        private static Vector2 SnapChangedEdges(float min, float max, float previousMin, float previousMax)
        {
            var minChanged = !Mathf.Approximately(min, previousMin);
            var maxChanged = !Mathf.Approximately(max, previousMax);
            min = minChanged ? Mathf.Round(min) : previousMin;
            max = maxChanged ? Mathf.Round(max) : previousMax;

            if (min > max)
            {
                if (minChanged && !maxChanged) min = max;
                else max = min;
            }

            return new Vector2(min, max);
        }

        private void DrawCurrentAreaCreateButtons()
        {
            const float SKIN = 2F;

            var topPos = SelectedArea.TopCenter() + Vector2.up * SKIN;
            var leftPos = SelectedArea.LeftCenter() + Vector2.left * SKIN;
            var rightPos = SelectedArea.RightCenter() + Vector2.right * SKIN;
            var bottomPos = SelectedArea.BottomCenter() + Vector2.down * SKIN;

            Handles.color = createButtonColor;

            TryDrawCreateButton(topPos, direction: Vector2.up, angle: 90F, distance: SelectedArea.height);
            TryDrawCreateButton(leftPos, direction: Vector2.left, angle: 180F, distance: SelectedArea.width);
            TryDrawCreateButton(rightPos, direction: Vector2.right, angle: 0F, distance: SelectedArea.width);
            TryDrawCreateButton(bottomPos, direction: Vector2.down, angle: 270F, distance: SelectedArea.height);
        }

        private void DrawCurrentAreaDeleteButton()
        {
            var position = SelectedArea.TopRight() - sceneButtonSize;

            Handles.color = deleteButtonColor;
            var deleteButtonDown = SceneButton.CrossButton(position, sceneButtonSize, 0F);

            if (deleteButtonDown) DeleteArea();
        }

        private void TryDrawCreateButton(Vector2 position, Vector2 direction, float angle, float distance)
        {
            var isAvailable = !confiner.Contains(position);
            var isDown = isAvailable && SceneButton.ArrowButton(position, sceneButtonSize, angle);
            if (isDown) CreateArea(direction, distance);
        }

        private void CreateArea(Vector2 direction, float distance)
        {
            var area = new Rect(SelectedArea) { width = 30f };
            area.position += direction * distance;

            Undo.RecordObject(confiner, "Create Area");
            confiner.Areas.Add(area);
            selectedAreaIndex = confiner.Areas.Count - 1;

            UpdateEditorGUI();
        }

        private void DeleteArea()
        {
            Undo.RecordObject(confiner, "Delete Area");
            confiner.Areas.RemoveAt(selectedAreaIndex);
            selectedAreaIndex = Mathf.Max(0, selectedAreaIndex - 1);
            EnsureValidSelection();

            UpdateEditorGUI();
        }

        private void UpdateEditorGUI()
        {
            PrefabUtility.RecordPrefabInstancePropertyModifications(confiner);
            EditorUtility.SetDirty(confiner);
        }
    }
}