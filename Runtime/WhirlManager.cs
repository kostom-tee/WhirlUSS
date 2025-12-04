using System.Collections.Generic;
using Kostom.WhirlUSS.Util;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Kostom.WhirlUSS
{
    public sealed class WhirlManager: MonoBehaviour
    {
        public static WhirlManager? manager;
        [SerializeField] Theme[] theme = new Theme[0];
        [SerializeField] WhirlCompilerSettings settings;

        internal static Dictionary<string, Dictionary<string, (StaticValue value, UssVariableValue ussValue)>>? ParsedTheme;
        internal static Dictionary<string, Component>? ParseCustomComponent;
        internal static Dictionary<string, UtilityCombo>? ParsedCustomCombo;
        internal static float DefaultSpacing
        {
            get
            {
                float val = 4;
                if (ParsedTheme != null && ParsedTheme.ContainsKey("spacing") && ParsedTheme["spacing"].ContainsKey("default"))
                {
                    if (!float.TryParse(ParsedTheme["spacing"]["default"].value.Render().Replace("px", "").Trim(), out val))
                    {
                        val = 4;
                    }
                }
                return val;
            }
        }

        ResponsiveStyleSheet? ResponsiveStyleSheet;

        private void OnEnable()
        {
            if (manager == null)
            {
                manager = this;
                DontDestroyOnLoad(this);
            }

            ParsedTheme = new Dictionary<string, Dictionary<string, (StaticValue value, UssVariableValue ussValue)>>();
            theme.ParseTheme(ParsedTheme, false);

            InitializeResponsive(settings);
            SceneManager.activeSceneChanged += SceneManager_activeSceneChanged;
        }

        private void OnDisable()
        {
            ParsedTheme?.Clear();
            ResponsiveStyleSheet?.Reset();
            SceneManager.activeSceneChanged -= SceneManager_activeSceneChanged;
        }

        private void Initialize()
        {
            ResponsiveStyleSheet ??= new ResponsiveStyleSheet();
            var rootElement = FindAnyObjectByType<UIDocument>().rootVisualElement;
            ResponsiveStyleSheet?.SetWhirlSettings(settings);
            ResponsiveStyleSheet?.SetRootElement(rootElement.panel.visualTree);
            ResponsiveStyleSheet?.SetParsedTheme(ParsedTheme);
            ResponsiveStyleSheet?.SetParsedCustomComponent(ParseCustomComponent);
            ResponsiveStyleSheet?.Initialize();
        }

        private void SceneManager_activeSceneChanged(Scene previousScene, Scene newScene)
        {
            if (previousScene.IsValid() && newScene.IsValid())
            {
                Initialize();
            }
        }

        internal bool IsRuntimeElement(VisualElement element)
        {
            return element.panel.visualTree == ResponsiveStyleSheet?.GetRootElement;
        }

        internal void AddClass(VisualElement element, params string[] classes)
        {
            ResponsiveStyleSheet?.AddClass(element, classes);
        }

        internal void RemoveClass(VisualElement element, params string[] classes)
        {
            ResponsiveStyleSheet?.RemoveClass(element, classes);
        }

        internal void AddChild(params VisualElement[] elements)
        {
            ResponsiveStyleSheet?.AddChild(elements);
        }

        internal void RemoveChild(params VisualElement[] elements)
        {
            ResponsiveStyleSheet?.RemoveChild(elements);
        }

        public void InitializeResponsive(WhirlCompilerSettings settings)
        {
            ParseCustomComponent = new Dictionary<string, Component>();
            ParsedCustomCombo = new Dictionary<string, UtilityCombo>();

            settings.utilityCombos.ParseUtilityCombo(ParsedCustomCombo);
            settings.styleComponents.ParseCustomComponent(ParseCustomComponent, ParsedCustomCombo);
            ResponsiveStyleSheet ??= new ResponsiveStyleSheet();

            Initialize();
        }
    }
}