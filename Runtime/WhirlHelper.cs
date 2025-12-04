using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kostom.WhirlUSS.Util
{
    public static class WhirlRuntimeHelper
    {
        public static Action<VisualElement, string[]>? EditorAddClass, EditorRemoveClass;
        public static Action<VisualElement[]>? EditorAddChild, EditorRemoveChild;
        public static Action<VisualElement, WhirlCompilerSettings>? EditorInitializeResponsive;

        public static List<string> ParseTheme(this Theme[] theme, Dictionary<string, Dictionary<string, (StaticValue, UssVariableValue)>> CustomTheme, bool OutputExtra = true)
        {
            List<string> extraRootVariable = new List<string>();

            //parse default
            foreach (var item in theme)
            {
                if (item.IsDefault)
                {
                    if (item.isActive && item.styleProperties != null)
                    {
                        foreach (var _theme in item.styleProperties)
                        {
                            ParseTheme(_theme);
                        }
                    }
                    break;
                }
            }

            //parse override
            foreach (var item in theme)
            {
                if (item.IsDefault) continue;
                if (item.isActive && item.styleProperties != null)
                {
                    foreach (var _theme in item.styleProperties)
                    {
                        ParseTheme(_theme);
                    }
                }
            }

            return extraRootVariable;

            void ParseTheme(StyleProperty theme)
            {
                if (string.IsNullOrEmpty(theme.property) || string.IsNullOrEmpty(theme.value)) return;

                StaticValue staticUSS = new StaticValue(theme.value);
                UssVariableValue varUSS = new UssVariableValue(theme.property);


                if (theme.property.StartsWith("--color-"))
                {
                    if (!CustomTheme.ContainsKey("color"))
                    {
                        CustomTheme.Add("color", new Dictionary<string, (StaticValue, UssVariableValue)>());
                    }
                    var val = theme.property["--color-".Length..];
                    if (string.IsNullOrEmpty(val.Trim())) return;
                    if (!CustomTheme["color"].ContainsKey(val))
                    {
                        CustomTheme["color"].Add(val, (staticUSS, varUSS));
                    }
                    else
                    {
                        CustomTheme["color"][val] = (staticUSS, varUSS);
                    }
                }
                else if (theme.property.StartsWith("--font-"))
                {
                    if (!CustomTheme.ContainsKey("font"))
                    {
                        CustomTheme.Add("font", new Dictionary<string, (StaticValue, UssVariableValue)>());
                    }

                    var val = theme.property["--font-".Length..];
                    if (string.IsNullOrEmpty(val.Trim())) return;
                    if (!CustomTheme["font"].ContainsKey(val))
                    {
                        CustomTheme["font"].Add(val, (staticUSS, varUSS));
                    }
                    else
                    {
                        CustomTheme["font"][val] = (staticUSS, varUSS);
                    }
                }
                else if (theme.property.StartsWith("--text-"))
                {
                    if (!CustomTheme.ContainsKey("text"))
                    {
                        CustomTheme.Add("text", new Dictionary<string, (StaticValue, UssVariableValue)>());
                    }

                    var val = theme.property["--text-".Length..];
                    if (string.IsNullOrEmpty(val.Trim())) return;
                    if (!CustomTheme["text"].ContainsKey(val))
                    {
                        CustomTheme["text"].Add(val, (staticUSS, varUSS));
                    }
                    else
                    {
                        CustomTheme["text"][val] = (staticUSS, varUSS);
                    }
                }
                else if (theme.property.StartsWith("--font-weight-"))
                {
                    if (!CustomTheme.ContainsKey("font-weight"))
                    {
                        CustomTheme.Add("font-weight", new Dictionary<string, (StaticValue, UssVariableValue)>());
                    }

                    var val = theme.property["--font-weight-".Length..];
                    if (string.IsNullOrEmpty(val.Trim())) return;
                    if (!CustomTheme["font-weight"].ContainsKey(val))
                    {
                        CustomTheme["font-weight"].Add(val, (staticUSS, varUSS));
                    }
                    else
                    {
                        CustomTheme["font-weight"][val] = (staticUSS, varUSS);
                    }
                }
                else if (theme.property.StartsWith("--tracking-"))
                {
                    if (!CustomTheme.ContainsKey("tracking"))
                    {
                        CustomTheme.Add("tracking", new Dictionary<string, (StaticValue, UssVariableValue)>());
                    }

                    var val = theme.property["--tracking-".Length..];
                    if (string.IsNullOrEmpty(val.Trim())) return;
                    if (!CustomTheme["tracking"].ContainsKey(val))
                    {
                        CustomTheme["tracking"].Add(val, (staticUSS, varUSS));
                    }
                    else
                    {
                        CustomTheme["tracking"][val] = (staticUSS, varUSS);
                    }
                }
                else if (theme.property.StartsWith("--breakpoint-"))
                {
                    if (!CustomTheme.ContainsKey("breakpoint"))
                    {
                        CustomTheme.Add("breakpoint", new Dictionary<string, (StaticValue, UssVariableValue)>());
                    }

                    var val = theme.property["--breakpoint-".Length..];

                    if (string.IsNullOrEmpty(val.Trim())) return;

                    var bpUSS = new StaticValue(staticUSS.Render().Replace("px",""));
                    if (!CustomTheme["breakpoint"].ContainsKey(val))
                    {
                        CustomTheme["breakpoint"].Add(val, (bpUSS, varUSS));
                    }
                    else
                    {
                        CustomTheme["breakpoint"][val] = (bpUSS, varUSS);
                    }
                }
                else if (theme.property.StartsWith("--spacing-"))
                {
                    if (!CustomTheme.ContainsKey("spacing"))
                    {
                        CustomTheme.Add("spacing", new Dictionary<string, (StaticValue, UssVariableValue)>());
                    }

                    var val = theme.property["--spacing-".Length..];
                    if (string.IsNullOrEmpty(val.Trim())) return;
                    if (!CustomTheme["spacing"].ContainsKey(val))
                    {

                        CustomTheme["spacing"].Add(val, (staticUSS, varUSS));
                    }
                    else
                    {
                        CustomTheme["spacing"][val] = (staticUSS, varUSS);
                    }
                }
                else if (theme.property.StartsWith("--spacing"))
                {
                    if (!CustomTheme.ContainsKey("spacing"))
                    {
                        CustomTheme.Add("spacing", new Dictionary<string, (StaticValue, UssVariableValue)>());
                    }

                    if (!CustomTheme["spacing"].ContainsKey("default"))
                    {

                        CustomTheme["spacing"].Add("default", (staticUSS, varUSS));
                    }
                    else
                    {
                        CustomTheme["spacing"]["default"] = (staticUSS, varUSS);
                    }
                }
                else if (theme.property.StartsWith("--radius-"))
                {
                    if (!CustomTheme.ContainsKey("radius"))
                    {
                        CustomTheme.Add("radius", new Dictionary<string, (StaticValue, UssVariableValue)>());
                    }

                    var val = theme.property["--radius-".Length..];
                    if (string.IsNullOrEmpty(val.Trim())) return;
                    if (!CustomTheme["radius"].ContainsKey(val))
                    {
                        CustomTheme["radius"].Add(val, (staticUSS, varUSS));
                    }
                    else
                    {
                        CustomTheme["radius"][val] = (staticUSS, varUSS);
                    }
                }
                else if (theme.property.StartsWith("--shadow-"))
                {
                    if (!CustomTheme.ContainsKey("shadow"))
                    {
                        CustomTheme.Add("shadow", new Dictionary<string, (StaticValue, UssVariableValue)>());
                    }

                    var val = theme.property["--shadow-".Length..];
                    if (string.IsNullOrEmpty(val.Trim())) return;
                    if (!CustomTheme["shadow"].ContainsKey(val))
                    {
                        CustomTheme["shadow"].Add(val, (staticUSS, varUSS));
                    }
                    else
                    {
                        CustomTheme["shadow"][val] = (staticUSS, varUSS);
                    }
                }
                else if (theme.property.StartsWith("--blur-"))
                {
                    if (!CustomTheme.ContainsKey("blur"))
                    {
                        CustomTheme.Add("blur", new Dictionary<string, (StaticValue, UssVariableValue)>());
                    }

                    var val = theme.property["--blur-".Length..];
                    if (string.IsNullOrEmpty(val.Trim())) return;
                    if (!CustomTheme["blur"].ContainsKey(val))
                    {
                        CustomTheme["blur"].Add(val, (staticUSS, varUSS));
                    }
                    else
                    {
                        CustomTheme["blur"][val] = (staticUSS, varUSS);
                    }
                }
                else if (theme.property.StartsWith("--aspect-"))
                {
                    if (!CustomTheme.ContainsKey("aspect"))
                    {
                        CustomTheme.Add("aspect", new Dictionary<string, (StaticValue, UssVariableValue)>());
                    }

                    var val = theme.property["--aspect-".Length..];
                    if (string.IsNullOrEmpty(val.Trim())) return;
                    if (!CustomTheme["aspect"].ContainsKey(val))
                    {
                        CustomTheme["aspect"].Add(val, (staticUSS, varUSS));
                    }
                    else
                    {
                        CustomTheme["aspect"][val] = (staticUSS, varUSS);
                    }
                }
                else if (theme.property.StartsWith("--ease-"))
                {
                    if (!CustomTheme.ContainsKey("ease"))
                    {
                        CustomTheme.Add("ease", new Dictionary<string, (StaticValue, UssVariableValue)>());
                    }

                    var val = theme.property["--ease-".Length..];
                    if (string.IsNullOrEmpty(val.Trim())) return;
                    if (!CustomTheme["ease"].ContainsKey(val))
                    {
                        CustomTheme["ease"].Add(val, (staticUSS, varUSS));
                    }
                    else
                    {
                        CustomTheme["ease"][val] = (staticUSS, varUSS);
                    }
                }
                else if (theme.property.StartsWith("--animate-"))
                {
                    if (!CustomTheme.ContainsKey("animate"))
                    {
                        CustomTheme.Add("animate", new Dictionary<string, (StaticValue, UssVariableValue)>());
                    }

                    var val = theme.property["--animate-".Length..];
                    if (string.IsNullOrEmpty(val.Trim())) return;
                    if (!CustomTheme["animate"].ContainsKey(val))
                    {
                        CustomTheme["animate"].Add(val, (staticUSS, varUSS));
                    }
                    else
                    {
                        CustomTheme["animate"][val] = (staticUSS, varUSS);
                    }
                }
                else if (theme.property.StartsWith("container-"))
                {
                    if (!CustomTheme.ContainsKey("container"))
                    {
                        CustomTheme.Add("container", new Dictionary<string, (StaticValue, UssVariableValue)>());
                    }

                    var val = theme.property["--container-".Length..];
                    if (string.IsNullOrEmpty(val.Trim())) return;
                    if (!CustomTheme["container"].ContainsKey(val))
                    {
                        CustomTheme["container"].Add(val, (staticUSS, varUSS));
                    }
                    else
                    {
                        CustomTheme["container"][val] = (staticUSS, varUSS);
                    }
                }
                else if (OutputExtra)
                {
                    extraRootVariable.Add($"{theme.property}: {theme.value};");
                }
            }
        }

        public static void ParseCustomComponent(this StyleComponent[] styleComponent, Dictionary<string, Component> CustomComponent, Dictionary<string, UtilityCombo>? UtilityCombo = null)
        {
            foreach (var item in styleComponent)
            {
                if (item.components == null) continue;

                foreach (var component in item.components)
                {
                    if (component == null) continue;

                    if (UtilityCombo != null)
                    {
                        if (!string.IsNullOrEmpty(component.selector) && !UtilityCombo.ContainsKey(component.selector))
                        {
                            CustomComponent.Add(component.selector, component);
                        }
                        else if (!string.IsNullOrEmpty(component.selector) && UtilityCombo.ContainsKey(component.selector))
                        {
                            CustomComponent[component.selector] = component;
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(component.selector))
                        {
                            CustomComponent.Add(component.selector, component);
                        }
                        else if (!string.IsNullOrEmpty(component.selector))
                        {
                            CustomComponent[component.selector] = component;
                        }
                    }
                }
            }
        }

        public static void ParseUtilityCombo(this StyleUtilityCombo[] combos, Dictionary<string, UtilityCombo> CustomCombo)
        {
            foreach (var item in combos)
            {
                if (item.utilityCombos == null) continue;

                foreach (var utility in item.utilityCombos)
                {
                    if (utility == null) continue;
                    if (!string.IsNullOrEmpty(utility.selector) && !CustomCombo.ContainsKey(utility.selector))
                    {
                        CustomCombo.Add(utility.selector, utility);
                    }
                    else if (!string.IsNullOrEmpty(utility.selector) && CustomCombo.ContainsKey(utility.selector))
                    {
                        CustomCombo[utility.selector] = utility;
                    }
                }
            }
        }

        public static string DecodeClass(this string str) => str
            .Replace("---", ":")
            .Replace("_b_", "[")
            .Replace("_B_", "]")
            .Replace("_p_", "(")
            .Replace("_P_", ")")
            .Replace("_s_", "/")
            .Replace("_c_", ",")
            .Replace("_gt_", ">")
            .Replace("_and_", "&")
            .Replace("_st_", "*");

        public static List<string> GetDecodedClasses(this VisualElement element)
        {
            var classes = element.GetClasses().ToList();
            for (int i = 0; i < classes.Count(); i++)
            {
                classes[i] = classes[i].DecodeClass();
            }
            return classes;
        }

        public static string EncodeClass(this string str) => str
            .Replace(":", "---")
            .Replace("[", "_b_")
            .Replace("]", "_B_")
            .Replace("(", "_p_")
            .Replace(")", "_P_")
            .Replace("/", "_s_")
            .Replace(",", "_c_")
            .Replace(">", "_gt_")
            .Replace("&", "_and_")
            .Replace("*", "_st_");

        internal static void SetUpWhirlManager()
        {
            if(Application.isPlaying && WhirlManager.manager == null)
            {
                new GameObject("[WhirlManager]") { hideFlags = HideFlags.HideInHierarchy | HideFlags.HideInInspector }.AddComponent<WhirlManager>();
            }
        }

        public static T AddClass<T>(this T element, params string[] classes) where T : VisualElement
        {
            foreach (var item in classes)
            {
                if (element.GetDecodedClasses().Contains(item)) continue;
                element.AddToClassList(item.EncodeClass());
            }

            SetUpWhirlManager();

            //not added to root yet
            if (element.panel == null || element.panel.visualTree == null)
            {
                return element;
            }

            if (Application.isPlaying && WhirlManager.manager!.IsRuntimeElement(element))
            {
                WhirlManager.manager.AddClass(element, classes);
            }
            else
            {
                EditorAddClass?.Invoke(element, classes);
            }
            return element;
        }

        public static T RemoveClass<T>(this T element, params string[] classes) where T : VisualElement
        {
            foreach (var item in classes)
            {
                if (!element.GetDecodedClasses().Contains(item)) continue;
                element.RemoveFromClassList(item.EncodeClass());
            }

            SetUpWhirlManager();
            //not added to root yet
            if (element.panel == null || element.panel.visualTree == null)
            {
                return element;
            }
            if (Application.isPlaying && WhirlManager.manager!.IsRuntimeElement(element))
            {
                WhirlManager.manager.RemoveClass(element, classes);
            }
            else
            {
                EditorRemoveClass?.Invoke(element, classes);
            }
            return element;
        }

        public static T AddChild<T> (this T element, params VisualElement[] elements) where T : VisualElement
        {
            foreach (var item in elements)
            {
                element.Add(item);
            }


            SetUpWhirlManager();
            //not added to root yet
            if (element.panel == null || element.panel.visualTree == null)
            {
                return element;
            }

            if (Application.isPlaying && WhirlManager.manager!.IsRuntimeElement(element))
            {
                WhirlManager.manager.AddChild(elements);
            }
            else
            {
                EditorAddChild?.Invoke(elements);
            }

            return element;
        }

        public static T RemoveChild<T>(this T element, params VisualElement[] elements) where T : VisualElement
        {
            foreach (var item in elements)
            {
                element.Remove(item);
            }

            SetUpWhirlManager();

            //not added to root yet
            if (element.panel == null || element.panel.visualTree == null)
            {
                return element;
            }

            if (Application.isPlaying && WhirlManager.manager!.IsRuntimeElement(element))
            {
                WhirlManager.manager.RemoveChild(elements);
            }
            else
            {
                EditorRemoveChild?.Invoke(elements);
            }
            return element;
        }

        public static void InitializeResponsive(this VisualElement element, WhirlCompilerSettings settings)
        {
            SetUpWhirlManager();

            //not added to root yet
            if (element.panel == null || element.panel.visualTree == null)
            {
                return;
            }

            if (Application.isPlaying && WhirlManager.manager!.IsRuntimeElement(element))
            {
                WhirlManager.manager.InitializeResponsive(settings);
            }
            else
            {
                EditorInitializeResponsive?.Invoke(element, settings);
            }
        }
    }
}