using Kostom.WhirlUSS.Util;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Kostom.WhirlUSS
{
    [CustomEditor(typeof(WhirlCompilerSettings)), CanEditMultipleObjects]
    internal class WhirlCompilerSettingsEditor : Editor
    {
        private SerializedProperty paths, styleSheet, utilityCombos, styleUtilities, styleComponents, responsiveBaseElements, utilityWhitelist;

        private void OnEnable()
        {
            paths = serializedObject.FindProperty("paths");
            styleSheet = serializedObject.FindProperty("styleSheet");
            utilityCombos = serializedObject.FindProperty("utilityCombos");
            styleUtilities = serializedObject.FindProperty("styleUtilities");
            styleComponents = serializedObject.FindProperty("styleComponents");
            responsiveBaseElements = serializedObject.FindProperty("responsiveBaseElements");
            utilityWhitelist = serializedObject.FindProperty("utilityWhitelist");
        }

        public override VisualElement CreateInspectorGUI()
        {
            var container = new VisualElement();

            container.Add(new PropertyField(styleSheet));
            container.Add(paths.MakePropertyField());
            container.Add(utilityCombos.MakePropertyField());
            container.Add(styleUtilities.MakePropertyField());
            container.Add(styleComponents.MakePropertyField());
            container.Add(responsiveBaseElements.MakePropertyField());
            container.Add(utilityWhitelist.MakePropertyField());
            return container;
        }
    }

    [CustomPropertyDrawer(typeof(PathPicker))]
    internal class PathPickerEditor : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var container = new VisualElement
            {
                style =
            {
                flexDirection = FlexDirection.Row,
                flexGrow = 1,
                justifyContent = Justify.Center,
                alignItems = Align.Center
            }
            };

            if (string.IsNullOrEmpty(property.FindPropertyRelative("path").stringValue))
            {
                property.FindPropertyRelative("path").stringValue = "Assets";
            }

            container.Add(new PropertyField(property.FindPropertyRelative("path"))
            {
                style =
            {
                flexGrow = 1
            }
            });
            var btn = new Button { text = "Browse" };

            btn.clicked += () =>
            {
                string selectedPath = EditorUtility.OpenFolderPanel("Select Root Folder", "Assets", "");
                if (!string.IsNullOrEmpty(selectedPath))
                {
                    if (selectedPath.Split("Assets").Length == 2)
                        property.FindPropertyRelative("path").stringValue = selectedPath[selectedPath.LastIndexOf("Assets")..];
                    else if (selectedPath.Split("Assets").Length > 2)
                        property.FindPropertyRelative("path").stringValue = selectedPath[selectedPath.IndexOf("Assets")..];

                    property.serializedObject.ApplyModifiedProperties();
                }
            };

            container.Add(btn);
            return container;
        }
    }
}