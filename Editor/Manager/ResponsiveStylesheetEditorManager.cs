using System.Collections.Generic;
using System.Linq;
using Kostom.WhirlUSS.Util;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kostom.WhirlUSS
{
	[InitializeOnLoad]
	internal static class ResponsiveStylesheetEditorManager
	{
        static double lastCheck;
        static List<EditorWindow> lastWindows = new List<EditorWindow>();
        static List<EditorWindow> newlyOpenWindow = new List<EditorWindow>();
        static List<EditorWindow> newlyClosedWindow = new List<EditorWindow>();

        internal static readonly Dictionary<EditorWindow, ResponsiveStyleSheet> ElementsWithRSS;
        static ResponsiveStylesheetEditorManager()
        {
            lastCheck = 0;
            ElementsWithRSS = new Dictionary<EditorWindow, ResponsiveStyleSheet>();


            EditorApplication.update += CheckOpenWindows;
            WhirlRuntimeHelper.EditorAddClass += EditorAddClass;
            WhirlRuntimeHelper.EditorRemoveClass += EditorRemoveClass;

            WhirlRuntimeHelper.EditorAddChild += EditorAddChild;
            WhirlRuntimeHelper.EditorRemoveChild += EditorRemoveChild;

            WhirlRuntimeHelper.EditorInitializeResponsive += EditorHelper.InitializeResponsive;
        }

        private static void EditorAddClass(VisualElement element, string[] classes)
        {
            foreach (var item in ElementsWithRSS)
            {
                item.Value.AddClass(element, classes);
            }
        }

        private static void EditorRemoveClass(VisualElement element, string[] classes)
        {
            foreach (var item in ElementsWithRSS)
            {
                item.Value.RemoveClass(element, classes);
            }
        }

        private static void EditorAddChild(VisualElement[] elements)
        {
            foreach (var item in ElementsWithRSS)
            {
                item.Value.AddChild(elements);
            }
        }

        private static void EditorRemoveChild(VisualElement[] elements)
        {
            foreach (var item in ElementsWithRSS)
            {
                item.Value.RemoveChild(elements);
            }
        }

        private static void CheckOpenWindows()
        {
            if (EditorApplication.timeSinceStartup - lastCheck < 1.0)
                return;

            GetWindows();
            ProcessWindow();
        }

        private static void GetWindows()
        {
            lastCheck = EditorApplication.timeSinceStartup;

            var currentWindows = GetAllWindows();
            newlyOpenWindow = currentWindows.Except(lastWindows).Except(ElementsWithRSS.Keys).ToList();

            //get inspector window
            var inspector = currentWindows.FirstOrDefault(IsInspector);
            if (inspector != null)
            {
                newlyOpenWindow.Add(inspector);
            }

            newlyClosedWindow = lastWindows.Except(currentWindows).ToList();

            lastWindows = currentWindows;
        }

        private static List<EditorWindow> GetAllWindows()
        {
            return Resources.FindObjectsOfTypeAll<EditorWindow>().ToList();
        }

        private static void ProcessWindow()
        {
            if (newlyClosedWindow.Any())
            {
                foreach (var window in newlyClosedWindow)
                {
                    string key = $"{window.titleContent.text}-{window.GetType().Name}-{window.rootVisualElement.name}";
                    if (!ElementsWithRSS.ContainsKey(window)) continue;
                    ElementsWithRSS[window].Reset();
                    ElementsWithRSS.Remove(window);
                }
                newlyClosedWindow.Clear();
            }
        }

        internal static EditorWindow? GetParent(VisualElement element)
        {
            GetWindows();
            //on newly opened
            foreach (var item in newlyOpenWindow)
            {
                if (IsDescendant(item.rootVisualElement, element))
                    return item;
            }


            //on new compilation
            var allWindows = GetAllWindows();
            foreach (var item in allWindows)
            {
                if (IsDescendant(item.rootVisualElement, element))
                    return item;
            }

            return null;
        }

        internal static void AddAndInitialize(EditorWindow window, WhirlCompilerSettings settings)
        {
            if (string.IsNullOrEmpty(window.titleContent.text)) return;
            if (!window.rootVisualElement.name.StartsWith("rootVisualContainer")) return;
            if ((!IsInspector(window) && ElementsWithRSS.ContainsKey(window)) || IsUIBuilder(window)) return;
            if (IsDebugger(window) || IsHierarchy(window)) return;

            if (IsInspector(window))
            {
                ElementsWithRSS[window].Reset();
                ElementsWithRSS[window].Initialize();
                return;
            }

            ElementsWithRSS.Add(window, new ResponsiveStyleSheet());
            ElementsWithRSS[window].SetParsedTheme(ProcessFile.CustomTheme);
            ElementsWithRSS[window].SetRootElement(window.rootVisualElement);
            ElementsWithRSS[window].Initialize(settings);
            newlyOpenWindow.Remove(window);
        }

        private static bool IsDescendant(VisualElement ancestor, VisualElement element)
        {
            return ancestor.Query<VisualElement>().ToList().FirstOrDefault((x) => x == element) != null;
        }
        private static bool IsInspector(EditorWindow window)
        {
            return window.titleContent.text == "Inspector" && window.GetType().Name == "InspectorWindow";
        }
        private static bool IsDebugger(EditorWindow window)
        {
            return window.titleContent.text == "UI Toolkit Debugger" && window.GetType().Name == "UIElementsDebugger";
        }
        private static bool IsHierarchy(EditorWindow window)
        {
            return window.titleContent.text == "Hierarchy" && window.GetType().Name == "SceneHierarchyWindow";
        }
        private static bool IsUIBuilder(EditorWindow window)
        {
            return window.titleContent.text == "UI Builder" && window.GetType().Name == "Builder";
        }
    }

    internal class TestWindow : EditorWindow
    {
        private static StyleSheet? StyleSheet
        {
            get
            {
                string[] guids = AssetDatabase.FindAssets("t:StyleSheet", new[] { "Assets" });
                StyleSheet? sheet = default;

                foreach (var guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    var asset = AssetDatabase.LoadAssetAtPath<StyleSheet>(path);

                    if (asset.name == "ExampleUSS")
                    {
                        sheet = asset;
                        break;
                    }
                }

                return sheet;
            }
        }
        private WhirlCompilerSettings? Settings;

        private void OnEnable()
        {
            var val = Util.EditorHelper.GetAllWhirlSettings;
            if(val.Length > 0)
            {
                Settings = val[0];
            }
        }

        //[MenuItem("Tools/Test")]
        private static void CreateMenu()
        {
            var edt = GetWindow<TestWindow>();
            edt.titleContent = new GUIContent("Test Window");
            edt.minSize = new Vector2(200, 200);
        }

        private void CreateGUI()
        {
            StyleSheet? sheet = StyleSheet;
            if (sheet != null) {
                rootVisualElement.styleSheets.Add(sheet);
            }

            var container = new VisualElement
            {
                name = "container",
                style =
                {
                    width = Length.Percent(100),
                    height = Length.Percent(100),
                }
            };
            container.AddClass("gap-5");
            container.Add(new VisualElement
            {
                style =
                {
                    width = Length.Percent(100),
                    height = 40,
                    backgroundColor = Color.red
                }
            });
            container.Add(new VisualElement
            {
                style =
                {
                    width = Length.Percent(100),
                    height = 40,
                    backgroundColor = Color.red
                }
            });
            container.Add(new VisualElement
            {
                style =
                {
                    width = Length.Percent(100),
                    height = 40,
                    backgroundColor = Color.red
                }
            });

            rootVisualElement.AddChild(container);

            if (Settings != null)
                rootVisualElement.InitializeResponsive(Settings);
        }
    }
}