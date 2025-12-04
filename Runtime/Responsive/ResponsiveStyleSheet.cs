using System.Collections.Generic;
using Kostom.WhirlUSS.Util;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kostom.WhirlUSS
{
	public class ResponsiveStyleSheet
	{
        private VisualElement? rootElement;
        private WhirlCompilerSettings? Settings;

        public List<ResponsiveBaseElement>? Elements;
        public Dictionary<string, Dictionary<string, (StaticValue value, UssVariableValue ussValue)>>? ParsedTheme { get; private set; }
        public Dictionary<string, Component>? ParseCustomComponent { get; private set; }

        public float DefaultSpacing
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

        public void Initialize(WhirlCompilerSettings settings)
        {
            if (Settings != null && Settings == settings) return;
            Settings = settings;
            ParseCustomComponent = new Dictionary<string, Component>();
            Dictionary<string, UtilityCombo> ParsedCustomCombo = new Dictionary<string, UtilityCombo>();

            settings.utilityCombos.ParseUtilityCombo(ParsedCustomCombo);
            settings.styleComponents.ParseCustomComponent(ParseCustomComponent, ParsedCustomCombo);
            Initialize();
        }

        public void Initialize()
        {
            if (rootElement == null) return;
            InitElements();
            if (Elements == null) return;
            Elements?.ForEach(x => x.TryAddResponsiveStyleSheet(this));
            var allChildren = rootElement.Query<VisualElement>().ToList();
            foreach (var element in allChildren)
            {
                Elements?.ForEach(x =>
                {
                    if (x.CheckCompatibility(element))
                    {
                        x.AddElement(element);
                    }
                });
            }
        }

        public void AddClass(VisualElement element, params string[] classes)
        {
            Elements?.ForEach(x =>
            {
                if (x.Elements != null && x.Elements.Contains(element))
                {
                    foreach (var item in classes)
                    {
                        if (x.CheckCompatibility(item.DecodeClass()))
                            x.OnClassAdded(element, item.DecodeClass());
                    }
                }
                else
                {
                    if (x.CheckCompatibility(element))
                    {
                        x.AddElement(element);
                    }
                }
            });
        }

        public void RemoveClass(VisualElement element, string[] classes)
        {
            Elements?.ForEach(x =>
            {
                if (x.Elements != null && x.Elements.Contains(element))
                {
                    foreach (var item in classes)
                    {
                        if (x.CheckCompatibility(item.DecodeClass()))
                        {
                            x.OnClassRemoved(element, item.DecodeClass());
                        }
                    }

                    if (x.CanRemoveElement(element))
                    {
                        x.RemoveElement(element);
                    }
                }
            });
        }

        public void AddChild(params VisualElement[] elements)
        {
            foreach (var item in elements)
            {
                var allChildren = item.Query<VisualElement>().ToList();
                allChildren.Insert(0, item);
                foreach (var _element in allChildren)
                {
                    Elements?.ForEach(x =>
                    {
                        if (x.CheckCompatibility(_element))
                        {
                            x.TryAddResponsiveStyleSheet(this);
                            x.AddElement(_element);
                        }
                    });
                }

            }
        }

        public void RemoveChild(params VisualElement[] elements)
        {
            foreach (var item in elements)
            {
                var allChildren = item.Query<VisualElement>().ToList();
                allChildren.Insert(0, item);
                foreach (var _element in allChildren)
                {
                    Elements?.ForEach(x =>
                    {
                        x.RemoveElement(_element);
                    });
                }

            }
        }

        public void SetRootElement(VisualElement rootElement)
        {
            this.rootElement = rootElement;
        }

        public void SetParsedTheme(Dictionary<string, Dictionary<string, (StaticValue, UssVariableValue)>>? ParsedTheme)
        {
            this.ParsedTheme = ParsedTheme;
        }

        public void SetParsedCustomComponent(Dictionary<string, Component>? ParseCustomComponent)
        {
            this.ParseCustomComponent = ParseCustomComponent;
        }

        public void Reset()
        {
            if (rootElement == null) return;
            Elements?.ForEach(x => x.ResetInternal(rootElement));
        }

        internal void SetWhirlSettings(WhirlCompilerSettings settings)
        {
            Settings = settings;
        }

        private void InitElements()
        {
            Elements = new List<ResponsiveBaseElement>
            {
                ScriptableObject.CreateInstance<MediaQuery>(),
                ScriptableObject.CreateInstance<Orientation>(),
                ScriptableObject.CreateInstance<Gap>(),
            };

            if(Settings != null)
                Elements.AddRange(Settings.responsiveBaseElements);
        }

        public VisualElement? GetRootElement => rootElement;

    }
}

