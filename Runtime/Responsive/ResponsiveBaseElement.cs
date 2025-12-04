using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.UIElements;
using Kostom.WhirlUSS.Util;

namespace Kostom.WhirlUSS
{
    public abstract class ResponsiveBaseElement: ScriptableObject
    {
        public ResponsiveStyleSheet? ResponsiveStyleSheet { get; internal set; }
        internal List<VisualElement> Elements { get; private set; } = new List<VisualElement>();
        public abstract bool CheckCompatibility(string @class);
        public abstract void Reset(VisualElement element);
        public abstract void Initialize(VisualElement element);
        public abstract bool CanRemoveElement(VisualElement element);
        public virtual void OnClassAdded(VisualElement element, string @class) { }
        public virtual void OnClassRemoved(VisualElement element, string @class) { }
        public List<string>? GetCompatibleClasses(VisualElement element)
        {
            if (element == null || Elements == null || !Elements.Contains(element)) return default;
            var classes = element.GetDecodedClasses();
            var compatibleClasses = classes.FindAll(CheckCompatibility);

            for (int i = 0; i < compatibleClasses.Count; i++)
            {
                compatibleClasses[i] = compatibleClasses[i].DecodeClass();
            }

            if (ResponsiveStyleSheet != null && ResponsiveStyleSheet.ParseCustomComponent != null)
            {
                var res = ResponsiveStyleSheet.ParseCustomComponent.Where(x => classes.Contains(x.Key)).Where(x => x.Value.utilities.Any(x => CheckCompatibility(x))).SelectMany(x => x.Value.utilities).Distinct().ToList();
                if (res != null && res.Any())
                {
                    if (GetType() == typeof(MediaQuery))
                    {
                        Debug.LogWarning("Media Query won't work in style component, add it to the element class instead");
                    }
                    else if(GetType() == typeof(Orientation))
                    {
                        Debug.LogWarning("Orientation Query won't work in style component, add it to the element class instead");

                    }
                    else
                    {
                        compatibleClasses.AddRange(res.FindAll(CheckCompatibility));
                    }
                }
            }
            return compatibleClasses.Any() ? compatibleClasses : default;
        }
        public VisualElement? GetRootElement(VisualElement element)
        {
            if (element.panel == null || element.panel.visualTree == null)
            {
                return null;
            }

            //Checking for ui builder panel and regular panel
            return element.panel.visualTree.Q<VisualElement>(name: "canvas", className: "unity-builder-viewport__canvas") ?? element.panel.visualTree;
        }

        internal void ResetInternal()
        {
            Elements.ForEach(Reset);
        }
        internal void ResetInternal(VisualElement element)
        {
            if (Elements != null && Elements.Contains(element))
            {
                Reset(element);
                Elements.Remove(element);
            }
        }
        internal bool CheckCompatibility(VisualElement element)
        {
            var classes = element.GetClasses();
            foreach (var item in classes)
            {
                if (CheckCompatibility(item.DecodeClass())) return true;
            }

            if (ResponsiveStyleSheet == null || ResponsiveStyleSheet.ParseCustomComponent == null) return false;

            var res = ResponsiveStyleSheet.ParseCustomComponent.AsParallel().Where(x => classes.Contains(x.Key)).Where(x => x.Value.utilities.Any(x => CheckCompatibility(x))).SelectMany(x => x.Value.utilities).Distinct().ToList();

            if (res == null || !res.Any()) return false;

            return true;
        }
        internal void AddElement(VisualElement element)
        {
            if (Elements.Contains(element)) return;
            Elements.Add(element);
            Initialize(element);
        }

        internal void TryAddResponsiveStyleSheet(ResponsiveStyleSheet responsiveStyle)
        {
            ResponsiveStyleSheet = responsiveStyle;
        }
        internal void RemoveElement(VisualElement element)
        {
            ResetInternal(element);
        }

        ~ResponsiveBaseElement()
        {
            ResetInternal();
        }
    }
}

