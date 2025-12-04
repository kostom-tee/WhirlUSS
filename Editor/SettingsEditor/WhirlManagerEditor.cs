using System;
using Kostom.WhirlUSS.Util;
using UnityEditor;
using UnityEngine.UIElements;

namespace Kostom.WhirlUSS
{
	[CustomEditor(typeof(WhirlManager))]
	public class WhirlManagerEditor_:Editor
	{
        private SerializedProperty theme, settings;
        private void OnEnable()
        {
            theme = serializedObject.FindProperty("theme");
            settings = serializedObject.FindProperty("settings");
        }

        public override VisualElement CreateInspectorGUI()
        {
            var container = new VisualElement();
            container.Add(theme.MakePropertyField());
            container.Add(new UnityEditor.UIElements.PropertyField(settings));
            return container;
        }
    }
}

