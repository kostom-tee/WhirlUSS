using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Kostom.WhirlUSS.Util;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kostom.WhirlUSS
{
    [InitializeOnLoad]
    internal static class CompilationHooks
    {
        static CompilationHooks()
        {
            ProcessFile.Compile();
        }
    }

    internal class ChangeWatcher : AssetPostprocessor
    {
        static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            bool parsed = false;

            foreach (var item in importedAssets)
            {
                if (item.EndsWith(".asset"))
                {
                    var compilerSettings = AssetDatabase.LoadAssetAtPath<WhirlCompilerSettings>(item);
                    if (compilerSettings != null && compilerSettings.styleSheet != null)
                    {
                        ProcessFile.RefreshCombo(compilerSettings);
                        ProcessFile.RefreshComponent(compilerSettings);
                        ProcessFile.RefreshStyleUtility(compilerSettings);
                        ProcessFile.SaveUtilities(compilerSettings.styleSheet, ProcessFile.ProcessAllFiles(compilerSettings, true));
                        parsed = true;
                        continue;
                    }

                    var theme = AssetDatabase.LoadAssetAtPath<Theme>(item);
                    if (theme != null)
                    {
                        //reload all files
                        var settings = ProcessFile.WhirlCompilerSettings;

                        foreach (var setting in settings)
                        {
                            ProcessFile.SaveUtilities(setting.styleSheet, ProcessFile.ProcessAllFiles(setting, true));
                        }
                        parsed = true;
                        continue;
                    }

                    var combo = AssetDatabase.LoadAssetAtPath<StyleUtilityCombo>(item);
                    if (combo != null)
                    {
                        var val = ProcessFile.WhirlCompilerSettings.Where(x => x.utilityCombos.FirstOrDefault(y => y.Equals(combo)) != null).ToList();

                        val.ForEach(x =>
                        {
                            ProcessFile.RefreshCombo(x);
                            ProcessFile.SaveUtilities(x.styleSheet, ProcessFile.ProcessAllFiles(x, true));
                        });

                        parsed = true;
                        continue;
                    }

                    var component = AssetDatabase.LoadAssetAtPath<StyleComponent>(item);
                    if (component != null)
                    {
                        var val = ProcessFile.WhirlCompilerSettings.Where(x => x.styleComponents.FirstOrDefault(y => y.Equals(component)) != null).ToList();
                        val.ForEach(x =>
                        {
                            ProcessFile.RefreshComponent(x);
                            ProcessFile.SaveUtilities(x.styleSheet, ProcessFile.ProcessAllFiles(x, true));
                        });

                        parsed = true;
                        continue;
                    }

                    var utilities = AssetDatabase.LoadAssetAtPath<StyleUtilities>(item);
                    if (utilities != null)
                    {
                        var val = ProcessFile.WhirlCompilerSettings.Where(x => x.styleUtilities.FirstOrDefault(y => y.Equals(utilities)) != null).ToList();
                        val.ForEach(x =>
                        {
                            ProcessFile.RefreshStyleUtility(x);
                            ProcessFile.SaveUtilities(x.styleSheet, ProcessFile.ProcessAllFiles(x, true));
                        });

                        parsed = true;
                        continue;
                    }
                }

                if (item.EndsWith(".uxml") || item.EndsWith(".cs"))
                {
                    var val = ProcessFile.WhirlCompilerSettings.Where(x => x.paths.FirstOrDefault(y => item.StartsWith(y.path)) != null).ToList();
                    if (val == null || val.Count == 0) continue;

                    val.ForEach(x =>
                    {
                        ProcessFile.SaveUtilities(x.styleSheet, ProcessFile.ProcessSingleFile(x, item));
                    });

                    parsed = true;
                    continue;
                }
            }

            foreach (var item in movedAssets)
            {
                if (item.EndsWith(".asset"))
                {
                    var compilerSettings = AssetDatabase.LoadAssetAtPath<WhirlCompilerSettings>(item);
                    if (compilerSettings != null && compilerSettings.styleSheet != null)
                    {
                        if (compilerSettings.utilityCombos.Length > 0 || compilerSettings.styleUtilities.Length > 0 || compilerSettings.styleComponents.Length > 0)
                        {
                            ProcessFile.SaveUtilities(compilerSettings.styleSheet, ProcessFile.ProcessAllFiles(compilerSettings, true));
                            parsed = true;
                        }
                        continue;
                    }

                    var theme = AssetDatabase.LoadAssetAtPath<Theme>(item);
                    if (theme != null)
                    {
                        //reload all files
                        var settings = ProcessFile.WhirlCompilerSettings;

                        foreach (var setting in settings)
                        {
                            ProcessFile.SaveUtilities(setting.styleSheet, ProcessFile.ProcessAllFiles(setting, true));
                        }
                        parsed = true;
                        continue;
                    }

                    var combo = AssetDatabase.LoadAssetAtPath<StyleUtilityCombo>(item);
                    if (combo != null)
                    {
                        var val = ProcessFile.WhirlCompilerSettings.Where(x => x.utilityCombos.FirstOrDefault(y => y.Equals(combo)) != null).ToList();

                        val.ForEach(x =>
                        {
                            ProcessFile.RefreshCombo(x);
                            ProcessFile.SaveUtilities(x.styleSheet, ProcessFile.ProcessAllFiles(x, true));
                        });

                        parsed = true;
                        continue;
                    }

                    var component = AssetDatabase.LoadAssetAtPath<StyleComponent>(item);
                    if (component != null)
                    {
                        var val = ProcessFile.WhirlCompilerSettings.Where(x => x.styleComponents.FirstOrDefault(y => y.Equals(component)) != null).ToList();

                        val.ForEach(x =>
                        {
                            ProcessFile.RefreshComponent(x);
                            ProcessFile.SaveUtilities(x.styleSheet, ProcessFile.ProcessAllFiles(x, true));
                        });

                        parsed = true;
                        continue;
                    }

                    var utilities = AssetDatabase.LoadAssetAtPath<StyleUtilities>(item);
                    if (utilities != null)
                    {
                        var val = ProcessFile.WhirlCompilerSettings.Where(x => x.styleUtilities.FirstOrDefault(y => y.Equals(utilities)) != null).ToList();

                        val.ForEach(x =>
                        {
                            ProcessFile.RefreshStyleUtility(x);
                            ProcessFile.SaveUtilities(x.styleSheet, ProcessFile.ProcessAllFiles(x, true));
                        });

                        parsed = true;
                        continue;
                    }
                }

                if (item.EndsWith(".uxml") || item.EndsWith(".cs"))
                {
                    var val = ProcessFile.WhirlCompilerSettings.Where(x => x.paths.FirstOrDefault(y => item.StartsWith(y.path)) != null).ToList();
                    if (val == null || val.Count == 0) continue;

                    val.ForEach(x =>
                    {
                        ProcessFile.SaveUtilities(x.styleSheet, ProcessFile.ProcessSingleFile(x, item));
                    });

                    parsed = true;
                    continue;
                }
            }

            if (parsed) return;
            ProcessFile.Compile();
        }
    }

    internal static class ProcessFile
    {
        public static float DefaultSpacing {
            get
            {
                float val = 4;
                if(CustomTheme.ContainsKey("spacing") && CustomTheme["spacing"].ContainsKey("default"))
                {
                    if (!float.TryParse(CustomTheme["spacing"]["default"].value.Render().Replace("px","").Trim(), out val)) {
                        val = 4;
                    }
                }
                return val;
            }
        }
        public static Theme[] StyleThemes
        {
            get
            {
                string[] guids = AssetDatabase.FindAssets("t:Theme", new[] { "Assets" });
                List<Theme> results = new List<Theme>();

                foreach (var guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    var asset = AssetDatabase.LoadAssetAtPath<Theme>(path);

                    if (asset != null && asset.isActive)
                        results.Add(asset);
                }

                return results.ToArray();
            }
        }
        public static WhirlCompilerSettings[] WhirlCompilerSettings
        {
            get
            {
                string[] guids = AssetDatabase.FindAssets("t:WhirlCompilerSettings", new[] { "Assets" });
                List<WhirlCompilerSettings> results = new List<WhirlCompilerSettings>();

                foreach (var guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    var asset = AssetDatabase.LoadAssetAtPath<WhirlCompilerSettings>(path);

                    if (asset != null)
                        results.Add(asset);
                }

                return results.ToArray();
            }
        }

        private static readonly Dictionary<WhirlCompilerSettings, Dictionary<string, (bool isComponent, List<string> properties)>> CachedUtilityReference = new Dictionary<WhirlCompilerSettings, Dictionary<string, (bool isComponent, List<string> properties)>>();
        private static readonly Dictionary<WhirlCompilerSettings, Dictionary<string, List<(string property, UssValue value)>>> CachedStyleUtilities = new Dictionary<WhirlCompilerSettings, Dictionary<string, List<(string property, UssValue value)>>>();
        private static readonly Dictionary<WhirlCompilerSettings, Dictionary<string, UtilityCombo>> CachedUtilityCombo = new Dictionary<WhirlCompilerSettings, Dictionary<string, UtilityCombo>>();
        private static readonly Dictionary<WhirlCompilerSettings, Dictionary<string, Component>> CachedCustomComponent = new Dictionary<WhirlCompilerSettings, Dictionary<string, Component>>();

        public static Dictionary<string, List<(string property, UssValue value)>> StyleUtilities { get; private set; } = new Dictionary<string, List<(string property, UssValue value)>>();
        public static Dictionary<string, UtilityCombo> UtilityCombo { get; private set; } = new Dictionary<string, UtilityCombo>();
        public static Dictionary<string, Component> CustomComponent { get; private set; } = new Dictionary<string, Component>();
        public static Dictionary<string, Dictionary<string, (StaticValue value, UssVariableValue ussValue)>> CustomTheme { get; private set; } = new Dictionary<string, Dictionary<string, (StaticValue value, UssVariableValue ussValue)>>();
        private static readonly List<string> ExtraRootVariables = new List<string>();

        public static void Compile()
        {
            CustomTheme.Clear();
            ExtraRootVariables.Clear();
            ExtraRootVariables.AddRange(StyleThemes.ParseTheme(CustomTheme));

            foreach (var item in WhirlCompilerSettings)
            {
                string[] paths = item.GetPaths();
                if (item.styleSheet == null || paths.Length == 0) return;

                InitCache(item);
                SaveUtilities(item.styleSheet, ProcessAllFiles(item));
            }
        }

        public static string ProcessAllFiles(WhirlCompilerSettings settings, bool RefreshUtilityReference = false)
        {
            string[] basePath = settings.GetPaths();
            if (basePath.Length == 0) return "";

            ProcessUtility(settings);

            Dictionary<string, (bool isComponent, List<string> properties)> UtilityReference;

            if (RefreshUtilityReference)
            {
                if (CachedUtilityReference.ContainsKey(settings))
                {
                    CachedUtilityReference[settings] = new Dictionary<string, (bool isComponent, List<string> properties)>();
                }
                else
                {
                    CachedUtilityReference.Add(settings, new Dictionary<string, (bool isComponent, List<string> properties)>());
                }
            }
            else if (!CachedUtilityReference.ContainsKey(settings))
            {
                CachedUtilityReference.Add(settings, new Dictionary<string, (bool isComponent, List<string> properties)>());
            }

            UtilityReference = CachedUtilityReference[settings];


            List<string> classes = new List<string>();
            classes.AddRange(settings.utilityWhitelist);

            string[] scriptPaths = GetAssetsWithPostfix(".cs", basePath);
            string[] uxmlPaths = GetAssetsWithPostfix(".uxml", basePath);
            string styles = "";

            foreach (var sp in scriptPaths)
            {
                GetValidClasses(sp, classes);
            }

            foreach (var sp in uxmlPaths)
            {
                GetValidClasses(sp, classes);
            }


            classes = classes.OrderBy(s => ClassParser.SplitByAST(s, ':').Count).ThenBy(s => s).OrderBy(s =>
            {
                var bp = GetBreakPoint(s);
                if (string.IsNullOrEmpty(bp)) return 0;
                if (float.TryParse(CustomTheme["breakpoint"][bp].value.Render(), out var val))
                {
                    return val;
                }
                return 0;
            }).OrderBy(s =>
            {
                var bp = ClassParser.SplitByAST(s, ':');
                if (bp.Count == 1) return 0;
                if (string.IsNullOrEmpty(bp.FirstOrDefault(x => x == "disabled"))) return 1;
                if (string.IsNullOrEmpty(bp.FirstOrDefault(x => x == "enabled"))) return 2;
                if (string.IsNullOrEmpty(bp.FirstOrDefault(x => x == "checked"))) return 3;
                if (string.IsNullOrEmpty(bp.FirstOrDefault(x => x == "active"))) return 4;
                if (string.IsNullOrEmpty(bp.FirstOrDefault(x => x == "hover"))) return 5;
                if (string.IsNullOrEmpty(bp.FirstOrDefault(x => x == "focus"))) return 5;

                return 0;
            }).ToList();

            foreach (var item in classes)
            {
                ClassParser.Parse(item, UtilityReference);
            }

            //moving components to the top so it's values can be overridden
            UtilityReference = UtilityReference.OrderBy(s => s.Value.isComponent ? 0 : 1).OrderBy(s => s.Key.StartsWith("._st_") ? 0 : 1).ToDictionary(s => s.Key, s=> s.Value);

            foreach (var (key, value) in UtilityReference)
            {
                if(key == ".gap-2 > .child-gap-x-2")


                if (value.properties == null) continue;
                styles += $"{ClassParser.WrapUss(key, value.properties)}\n";
            }

            return styles.Trim();
        }

        public static string ProcessSingleFile(WhirlCompilerSettings settings, string path)
        {
            List<string> classes = new List<string>();
            string styles = "";

            ProcessUtility(settings);
            GetValidClasses(path, classes);

            classes = classes.OrderBy(s => ClassParser.SplitByAST(s, ':').Count).ThenBy(s => s).OrderBy(s =>
            {
                var bp = GetBreakPoint(s);
                if (string.IsNullOrEmpty(bp)) return 0;
                if (float.TryParse(CustomTheme["breakpoint"][bp].value.Render(), out var val))
                {
                    return val;
                }
                return 0;
            }).OrderBy(s =>
            {
                var bp = ClassParser.SplitByAST(s, ':');
                byte val = byte.MaxValue;
                if (bp == null) return 0;

                val -= (byte)(!string.IsNullOrEmpty(bp.FirstOrDefault(x => x == "disabled")) ? 6 : 0);
                val -= (byte)(!string.IsNullOrEmpty(bp.FirstOrDefault(x => x == "enabled")) ? 5 : 0);
                val -= (byte)(!string.IsNullOrEmpty(bp.FirstOrDefault(x => x == "checked")) ? 4 : 0);
                val -= (byte)(!string.IsNullOrEmpty(bp.FirstOrDefault(x => x == "active")) ? 3 : 0);
                val -= (byte)(!string.IsNullOrEmpty(bp.FirstOrDefault(x => x == "hover")) ? 2 : 0);
                val -= (byte)(!string.IsNullOrEmpty(bp.FirstOrDefault(x => x == "focus")) ? 2 : 0);

                if (val == byte.MaxValue) return 0;
                return val;
            }).ThenBy(s => s).ToList();

            Dictionary<string, (bool isComponent, List<string> properties)> UtilityReference;

            if (CachedUtilityReference.ContainsKey(settings))
            {
                UtilityReference = CachedUtilityReference[settings];
            }
            else
            {
                UtilityReference = new Dictionary<string, (bool isComponent, List<string> properties)>();
                CachedUtilityReference.Add(settings, UtilityReference);
            }


            foreach (var item in classes)
            {
                ClassParser.Parse(item, UtilityReference);
            }

            //moving components to the top so it's values can be overridden
            UtilityReference = UtilityReference.OrderBy(s => s.Value.isComponent ? 0 : 1).ToDictionary(s => s.Key, s => s.Value);

            foreach (var (key, value) in UtilityReference)
            {
                if (value.properties == null) continue;

                styles += $"{ClassParser.WrapUss(key, value.properties)}\n";
            }

            return styles.Trim();
        }

        public static void SaveUtilities(StyleSheet styleSheet, string content)
        {
            if (styleSheet == null) return;
            string path = AssetDatabase.GetAssetPath(styleSheet);
            if (string.IsNullOrEmpty(path)) return;
            string fullPath = Path.Combine(Application.dataPath, path["Assets/".Length..]);

            if (!File.Exists(fullPath)) return;
            string style = string.Empty;

            //add root data
            string root = CompileRoot();
            
            if (!string.IsNullOrEmpty(root))
            {
                style = $":root{{\n{root.Trim()}\n}}";
            }
            style += $"\n{content}";

            File.WriteAllText(fullPath, style.Trim());

            EditorUtility.SetDirty(styleSheet);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void InitCache(WhirlCompilerSettings settings)
        {
            if (settings.styleUtilities.Length > 0 && !CachedStyleUtilities.ContainsKey(settings))
            {
                CachedStyleUtilities.Add(settings, new Dictionary<string, List<(string property, UssValue value)>>());

                foreach (var item in settings.styleUtilities)
                {
                    if (item.utilities == null) continue;

                    foreach (var utility in item.utilities)
                    {
                        if (!string.IsNullOrEmpty(utility.selector) && !CachedStyleUtilities[settings].ContainsKey(utility.selector))
                        {
                            CachedStyleUtilities[settings].Add(utility.selector, new List<(string property, UssValue value)>());
                            foreach (var styleProperty in utility.styleProperties)
                            {
                                if (string.IsNullOrEmpty(styleProperty.property) || string.IsNullOrEmpty(styleProperty.value)) continue;
                                CachedStyleUtilities[settings][utility.selector].Add((styleProperty.property, new StaticValue(styleProperty.value)));
                            }
                        }
                    }
                }
            }

            if (settings.utilityCombos.Length > 0 && !CachedUtilityCombo.ContainsKey(settings))
            {
                CachedUtilityCombo.Add(settings, new Dictionary<string, UtilityCombo>());
                settings.utilityCombos.ParseUtilityCombo(CachedUtilityCombo[settings]);
            }

            if (settings.styleComponents.Length > 0 && !CachedCustomComponent.ContainsKey(settings))
            {
                CachedCustomComponent.Add(settings, new Dictionary<string, Component>());
                settings.styleComponents.ParseCustomComponent(CachedCustomComponent[settings], CachedUtilityCombo.ContainsKey(settings) ? CachedUtilityCombo[settings] : null);
            }
        }

        public static void RefreshStyleUtility(WhirlCompilerSettings settings)
        {
            if (settings.styleUtilities.Length > 0) {
                if (CachedStyleUtilities.ContainsKey(settings))
                {
                    CachedStyleUtilities.Remove(settings);
                    RefreshStyleUtility(settings);
                }
                else 
                {
                    CachedStyleUtilities.Add(settings, new Dictionary<string, List<(string property, UssValue value)>>());

                    foreach (var item in settings.styleUtilities)
                    {
                        if (item.utilities != null)
                        {
                            foreach (var utility in item.utilities)
                            {
                                if (!string.IsNullOrEmpty(utility.selector) && !CachedStyleUtilities[settings].ContainsKey(utility.selector))
                                {
                                    CachedStyleUtilities[settings].Add(utility.selector, new List<(string property, UssValue value)>());
                                    foreach (var styleProperty in utility.styleProperties)
                                    {
                                        if (string.IsNullOrEmpty(styleProperty.property) || string.IsNullOrEmpty(styleProperty.value)) continue;
                                        CachedStyleUtilities[settings][utility.selector].Add((styleProperty.property, new StaticValue(styleProperty.value)));
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                if (CachedStyleUtilities.ContainsKey(settings))
                {
                    CachedStyleUtilities[settings] = new Dictionary<string, List<(string property, UssValue value)>>();
                    return;
                }

                CachedStyleUtilities.Add(settings, new Dictionary<string, List<(string property, UssValue value)>>());
            }
        }

        public static void RefreshComponent(WhirlCompilerSettings settings)
        {
            if (settings.styleComponents.Length > 0)
            {
                if (CachedCustomComponent.ContainsKey(settings))
                {
                    CachedCustomComponent.Remove(settings);
                    RefreshComponent(settings);
                }
                else
                {
                    CachedCustomComponent.Add(settings, new Dictionary<string, Component>());
                    settings.styleComponents.ParseCustomComponent(CachedCustomComponent[settings], CachedUtilityCombo.ContainsKey(settings) ? CachedUtilityCombo[settings] : null);
                }
            }
            else
            {
                if (CachedCustomComponent.ContainsKey(settings))
                {
                    CachedCustomComponent[settings] = new Dictionary<string, Component>();
                    return;
                }
                CachedCustomComponent.Add(settings, new Dictionary<string, Component>());
            }
        }

        public static void RefreshCombo(WhirlCompilerSettings settings)
        {
            if (settings.utilityCombos.Length > 0)
            {
                if (CachedUtilityCombo.ContainsKey(settings))
                {
                    CachedUtilityCombo.Remove(settings);
                    RefreshCombo(settings);
                }
                else
                {
                    CachedUtilityCombo.Add(settings, new Dictionary<string, UtilityCombo>());
                    settings.utilityCombos.ParseUtilityCombo(CachedUtilityCombo[settings]);
                }
            }
            else
            {
                if (CachedUtilityCombo.ContainsKey(settings))
                {
                    CachedUtilityCombo[settings] = new Dictionary<string, UtilityCombo>();
                    return;
                }
                CachedUtilityCombo.Add(settings, new Dictionary<string, UtilityCombo>());
            }
        }

        private static void ProcessUtility(WhirlCompilerSettings settings)
        {
            CustomTheme.Clear();
            ExtraRootVariables.Clear();
            ExtraRootVariables.AddRange(StyleThemes.ParseTheme(CustomTheme));

            if (CachedStyleUtilities.TryGetValue(settings, out var su)) {
                StyleUtilities = su;
            }

            if (CachedUtilityCombo.TryGetValue(settings, out var suc))
            {
                UtilityCombo = suc;
            }

            if (CachedCustomComponent.TryGetValue(settings, out var ccc))
            {
                CustomComponent = ccc;
            }
        }

        private static void GetValidClasses(string path, List<string> classes)
        {
            string fullPath = Path.Combine(Application.dataPath, path["Assets/".Length..]);
            string line, classValue;
            bool IsBlockComment = false;
            Regex regex = new Regex(@"@?""((?:\\.|[^""\\])*)""", RegexOptions.Compiled);
            MatchCollection matches;


            if (!File.Exists(fullPath))
            {
                return;
            }

            foreach (var _line in File.ReadLines(path))
            {
                line = _line.Trim();
                if (string.IsNullOrEmpty(line)) continue;
                if (line.StartsWith("//")) continue;
                if (!IsBlockComment && line.StartsWith("/*"))
                {
                    IsBlockComment = true;
                    if (line.EndsWith("*/"))
                    {
                        IsBlockComment = false;
                    }
                    continue;
                }
                else if (IsBlockComment && line.EndsWith("*/"))
                {
                    IsBlockComment = false;
                    continue;
                }
                else if (IsBlockComment)
                {
                    continue;
                }

                
                matches = regex.Matches(line);
                if (matches.Count > 0)
                {
                    for (int i = 0; i < matches.Count; i++)
                    {
                        classValue = ClassParser.ValidClassList(matches[i].Value.Replace("\"", ""));
                        if (string.IsNullOrEmpty(classValue)) continue;
                        classes.AddRange(classValue.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList().FindAll(x=> !classes.Contains(x)));
                    }
                }
            }

            return;
        }

        private static string CompileRoot()
        {
            string content = string.Empty;
            foreach (var item in CustomTheme)
            {
                foreach (var itemValue in item.Value)
                {
                    if(item.Key == "spacing" && itemValue.Key == "default")
                    {
                        content += $"\n--spacing: {itemValue.Value.value.Render()};";
                        continue;
                    }
                    content += $"\n--{item.Key}-{itemValue.Key}: {itemValue.Value.value.Render()};";
                }
            }

            foreach (var item in ExtraRootVariables)
            {
                content += $"\n{item}";
            }
            return content;
        }

        private static string GetBreakPoint(string @class)
        {
            if (CustomTheme == null || !CustomTheme.ContainsKey("breakpoint")) return string.Empty;

            return @class.Split(':', StringSplitOptions.RemoveEmptyEntries)[..^1].FirstOrDefault(x => CustomTheme["breakpoint"].ContainsKey(x));
        }

        private static string[] GetAssetsWithPostfix(string postfix, string[] basePath)
        {
            postfix = postfix.Trim();
            postfix = postfix.StartsWith(".") && postfix.Length > 1 ? postfix[1..] : postfix;

            string[] guids = AssetDatabase.FindAssets("t:Object", basePath);
            List<string> results = new List<string>();

            foreach (var guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                results.Add(path);
            }

            return results.ToArray();
        }
    }

    internal static class ClassParser
    {
        private static readonly List<IUtilityRule> Rules = new List<IUtilityRule>()
        {
            new CustomUtilities(),
            new Background(),
            new Arbitrary(),
            new Effects(),
            new Layout(),
            new Flexbox(),
            new Spacing(),
            new Sizing(),
            new Typograghy(),
            new Borders(),
            new Filters(),
            new Transitions(),
            new Transforms()
        };
        private static readonly CustomComponent CustomComponent = new CustomComponent();
        private static readonly Dictionary<string, PrefixType> PrefixTypes = new Dictionary<string, PrefixType>()
        {
            { "*", PrefixType.Selector },
            { "**", PrefixType.Selector },
            { "hover", PrefixType.Pseudo },
            { "active", PrefixType.Pseudo },
            { "inactive", PrefixType.Pseudo },
            { "focus", PrefixType.Pseudo },
            { "disabled", PrefixType.Pseudo },
            { "enabled", PrefixType.Pseudo },
            { "checked", PrefixType.Pseudo },
        };
        private static readonly List<ICustomUtility> CustomUtilities = new List<ICustomUtility>
        {
            new GapCustomUtility()
        };

        public static void Parse(string classList, Dictionary<string, (bool, List<string>)> utilityReference)
        {
            classList = WhirlRuntimeHelper.DecodeClass(classList);

            var (prefixes, baseClass) = ParsePrefixes(classList);
            
            if (Rules.FirstOrDefault(r => r.CanParse(baseClass)) != null)
            {
                string selector = BuildSelector(classList, prefixes);
                var rule = Rules.FirstOrDefault(r => r.CanParse(baseClass));

                if (utilityReference.ContainsKey(selector)) return;

                var val = rule.GetUssPropertyAndValue(baseClass);
                if (val == null)
                {
                    return;
                }

                List<string> cssBodies = new List<string>();
                foreach (var (property, value) in val)
                {
                    if (property == null || value == null) continue;
                    string cssBody = $"{property}: {value.Render()};";
                    if (cssBody.Trim().StartsWith(":"))
                    {
                        cssBody = cssBody[1..].Trim();
                    }
                    cssBodies.Add(cssBody);
                }

                utilityReference.Add(selector, (false, cssBodies));
            }
            else if (CustomUtilities.FirstOrDefault(r => r.CanParse(baseClass)) != null)
            {
                var rule = CustomUtilities.FirstOrDefault(r => r.CanParse(baseClass));
                var val = rule.GetUssPropertyAndValue(baseClass);

                if (val == null) return;

                List<string> cssBodies;
                string[]? altName = rule.AdditionalUtilityName(baseClass);
                
                for (int i = 0; i < val.Length; i++)
                {
                    cssBodies = new List<string>();
                    string selector = string.Empty;
                    
                    if (altName == null || i >= altName.Length)
                    {
                        selector = $"{BuildSelector(classList, prefixes)}";
                    }
                    else
                    {
                        selector = $"{BuildSelector(classList, prefixes, altName[i])}";
                    }


                    if (utilityReference.ContainsKey(selector)) continue;

                    foreach (var sp in val[i])
                    {
                        var (property, value) = sp.GetValues;
                        if (property == null || value == null) continue;
                        string cssBody = $"{property}: {value};";
                        if (cssBody.Trim().StartsWith(":"))
                        {
                            cssBody = cssBody[1..].Trim();
                        }
                        cssBodies.Add(cssBody);
                    }
                    utilityReference.Add(selector, (false, cssBodies));
                }
            }
            else if (CustomComponent.CanParse(baseClass))
            {
                ParseCustomComponent(baseClass, utilityReference);
            }
        }

        public static List<(string property, UssValue value)>? ParseAndGetPropertyAndValue(string className)
        {
            className = WhirlRuntimeHelper.DecodeClass(className);
            var (prefixes, baseClass) = ParsePrefixes(className);
            var rule = Rules.FirstOrDefault(r => r.CanParse(baseClass));

            if (rule == null) return null;

            var val = rule.GetUssPropertyAndValue(baseClass);
            if (val == null)
            {
                return null;
            }
            return val;
        }

        public static ICustomUtility? GetCustomUtility(string baseClassName)
        {
            baseClassName = WhirlRuntimeHelper.DecodeClass(baseClassName);
            
            //return if base utility rule contain selector
            if (Rules.FirstOrDefault(r => r.CanParse(baseClassName)) != null) return null;

            //return CustomUtilities/null
            return CustomUtilities.FirstOrDefault(r => r.CanParse(baseClassName));
        }

        public static string ValidClassList(string valueList)
        {

            valueList = WhirlRuntimeHelper.DecodeClass(valueList);
            var sb = new StringBuilder();
            var classes = valueList.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var fullClass in classes)
            {
                var (prefixes, baseClass) = ParsePrefixes(fullClass);

                if (Rules.FirstOrDefault(r => r.CanParse(baseClass)) != null)
                {
                    sb.Append(fullClass + ' ');
                }
                else if (CustomUtilities.FirstOrDefault(x => x.CanParse(baseClass)) != null){
                    sb.Append(fullClass + ' ');
                }
                else if (CustomComponent.CanParse(baseClass))
                {
                    sb.Append(fullClass + ' ');
                }
            }

            return sb.ToString().Trim();
        }

        private static void ParseCustomComponent(string className, Dictionary<string, (bool isComponent, List<string>)> utilityReference)
        {
            var val = CustomComponent.GetUssPropertyAndValueNoSelector(className);
            if (val != null)
            {
                List<string> cssBodies = new List<string>();
                string selector = BuildSelector(className);

                foreach (var (property, value) in val)
                {
                    if (property == null || value == null) continue;
                    string cssBody = $"{property}: {value.Render()};";
                    if (cssBody.Trim().StartsWith(":"))
                    {
                        cssBody = cssBody[1..].Trim();
                    }
                    cssBodies.Add(cssBody);
                }

                if (!utilityReference.ContainsKey(selector))
                {
                    utilityReference.Add(selector, (true, cssBodies));
                }
                else
                {
                    utilityReference[selector] = (true, cssBodies);
                }
            }

            var prop = CustomComponent.GetUssPropertyAndValueWithSelector(className);
            if(prop != null)
            {
                foreach (var item in prop)
                {
                    if (item.Value == null) continue;
                    List<string> cssBodies = new List<string>();
                    foreach (var (property, value) in item.Value)
                    {
                        if (property == null || value == null) continue;
                        string cssBody = $"{property}: {value.Render()};";
                        if (cssBody.Trim().StartsWith(":"))
                        {
                            cssBody = cssBody[1..].Trim();
                        }
                        cssBodies.Add(cssBody);
                    }

                    string selector = BuildSelector(className, item.Key, null);
                    
                    if (string.IsNullOrEmpty(selector.Trim())) continue;

                    if (!utilityReference.ContainsKey(selector))
                    {
                        utilityReference.Add(selector, (true, cssBodies));
                    }
                    else if (utilityReference[selector].isComponent)
                    {
                        utilityReference[selector] = (true, cssBodies);
                    }
                }
            }


            var customUtilityNS = CustomComponent.GetCustomUtilityNoSelector(className);
            if (customUtilityNS != null)
            {
                foreach (var (key, value) in customUtilityNS)
                {
                    string selector = BuildSelector(className, null, key);
                    if (utilityReference.ContainsKey(selector))
                    {
                        utilityReference[selector] = (true, value);
                        continue;
                    }

                    utilityReference.Add(selector, (true, value));
                }
            }

            var customUtilityWS = CustomComponent.GetCustomUtilityWithSelector(className);
            if(customUtilityWS != null)
            {
                foreach (var (key, value) in customUtilityWS)
                {
                    string selector = BuildSelector(string.Empty, null, key);
                    if (utilityReference.ContainsKey(selector))
                    {
                        utilityReference[selector] = (true, value);
                        continue;
                    }

                    utilityReference.Add(selector, (true, value));
                }
            }
        }

        public static (List<StatePrefix> prefixes, string baseClass) ParsePrefixes(string cls)
        {
            var parts = SplitByAST(cls, ':');

            var prefixes = new List<StatePrefix>();

            for (int i = 0; i < parts.Count - 1; i++)
            {
                var type = MarkStatePrefixType(parts[i]);
                if (type == null) continue;
                prefixes.Add(type);
            }

            string baseClass = parts[^1];
            return (prefixes, baseClass);
        }

        private static StatePrefix? MarkStatePrefixType(string part)
        {
            if (part.StartsWith("group"))
            {
                return new StatePrefix(part, PrefixType.Group);
            }
            if (part.StartsWith('[') && part.EndsWith(']') && part.Length > 1 && part[1] == '&')
            {
                return new StatePrefix(part, PrefixType.Arbitrary);
            }
            if (PrefixTypes.TryGetValue(part, out var type))
            {
                return new StatePrefix(part, type);
            }
            if (ProcessFile.CustomTheme.ContainsKey("breakpoints") && ProcessFile.CustomTheme["breakpoints"].TryGetValue(part, out _))
            {
                return new StatePrefix(part, PrefixType.Media);
            }

            return null;
        }

        public static string BuildSelector(string originalClass, List<StatePrefix>? prefixes = null, string? appendClass = null)
        {
            originalClass = WhirlRuntimeHelper.EncodeClass(originalClass);
            var escaped = WhirlRuntimeHelper.EncodeClass(originalClass);
            string selector = string.Empty;


            var groups = prefixes?.FindAll(x => x.Type == PrefixType.Group);
            var pseudo = prefixes?.FindAll(x => x.Type == PrefixType.Pseudo);
            var arb = prefixes?.FindAll(x => x.Type == PrefixType.Arbitrary);
            var allSelector = prefixes?.FindAll(x => x.Type == PrefixType.Selector);

            //group
            if (groups != null &&  groups.Any())
            {
                foreach (var p in groups)
                {
                    if (!p.Value.StartsWith("group-")) continue;

                    if (p.Value["group-".Length..].Contains('/'))
                    {
                        var val = MarkStatePrefixType(p.Value["group-".Length..].Split('/')[0]);
                        if (val == null) continue;

                        var _base = WhirlRuntimeHelper.EncodeClass($".group/{p.Value["group-".Length..].Split('/')[1]}");
                        selector += $"{_base + ParsePrefix(val)} > .{originalClass} {appendClass}, \n {_base + ParsePrefix(val)} .{originalClass} {appendClass}";
                        
                    }
                    else if (p.Value["group-".Length..].StartsWith('['))
                    {
                        var arbitrarySplit = SplitByAST(p.Value["group-".Length..], ':');
                        selector += $".group{arbitrarySplit[0][1..^1].Replace('_', ' ')} > .{originalClass} {appendClass}, \n.group{arbitrarySplit[0][1..^1].Replace('_', ' ')} .{originalClass} {appendClass}";
                    }
                    else
                    {
                        var val = MarkStatePrefixType(p.Value["group-".Length..]);
                        if (val == null) continue;
                        selector += $".group{ParsePrefix(val)} > .{originalClass} {appendClass}, \n.group{ParsePrefix(val)} .{originalClass} {appendClass}";
                    }
                }


                return selector;
            }

            selector += string.IsNullOrEmpty(escaped) ? "" : $".{escaped}";
            if (allSelector != null && allSelector.Any())
            {
                foreach (var p in allSelector!)
                {
                    if(p.Value == "*")
                    {
                        selector += $" > *";
                    }
                    else if (p.Value == "**")
                    {
                        selector += $" *";
                    }
                }
            }
            if ((pseudo != null && pseudo.Any()) || (arb != null && arb.Any()))
            {
                //pseudo first
                foreach (var p in pseudo!)
                {
                    selector += ParsePrefix(p);
                }

                //arbitrary next
                foreach (var p in arb!)
                {
                    selector += ParsePrefix(p);
                }
            }


            selector = string.IsNullOrEmpty(appendClass) ? selector : $"{selector} {appendClass}";
            return selector.Trim();

            static string? ParsePrefix(StatePrefix statePrefix)
            {
                if (statePrefix.Type == PrefixType.Pseudo)
                {
                    return $":{statePrefix.Value}";
                }
                else if (statePrefix.Type == PrefixType.Arbitrary)
                {
                    var returnValue = statePrefix.Value.StartsWith("[&") ? statePrefix.Value[2..^1].Replace('_', ' ') : statePrefix.Value[1..^1].Replace('_', ' ');
                    return $" {returnValue}";
                }

                return default;
            }
        }

        public static string WrapUss(string selector, List<string> cssBody)
        {
            string css = $"{selector} {{\n {CombinedCssBody()} \n}}";

            string CombinedCssBody()
            {
                string combCSS = "";

                foreach (var str in cssBody)
                {

                    combCSS += "\n" + str.Replace('_', ' ');
                }
                combCSS = combCSS.Trim();
                combCSS = combCSS.EndsWith(';') ? combCSS : $"{combCSS};";
                return combCSS.Trim();
            }

            return css;
        }

        public static List<string> SplitByAST(string _word, char splitChar)
        {
            string word = _word;
            List<string> value = new List<string>();
            bool inBracket = false, inSquareBracket = false, inQuote = false;
            int bracketCount = 0, squareBracketCount = 0, quoteCount = 0;
            string createdWord = "";

            while (!string.IsNullOrEmpty(word))
            {
                char c = word[0];
                word = word[1..];

                if (inSquareBracket || inBracket || inQuote)
                {
                    createdWord += c;
                }
                else
                {
                    if (c != splitChar)
                    {
                        createdWord += c;
                    }
                }

                if (!inBracket && c == '(')
                {
                    bracketCount++;
                    inBracket = true;
                    continue;
                }
                else if (inBracket && c == ')')
                {
                    bracketCount--;

                    if (bracketCount <= 0)
                    {
                        inBracket = false;
                    }
                    continue;
                }
                else if (inBracket && c == '(')
                {
                    bracketCount++;
                    continue;
                }

                if (!inSquareBracket && c == '[')
                {
                    squareBracketCount++;
                    inSquareBracket = true;
                    continue;
                }
                else if (inSquareBracket && c == ']')
                {
                    squareBracketCount--;
                    if (squareBracketCount <= 0)
                    {
                        inSquareBracket = false;
                    }
                    continue;
                }
                else if (inSquareBracket && c == '[')
                {
                    squareBracketCount++;
                    continue;
                }

                if (!inQuote && c == '"')
                {
                    quoteCount++;
                    inQuote = true;
                    continue;
                }
                else if (inQuote && c == '"')
                {
                    quoteCount--;

                    if (quoteCount <= 0)
                    {
                        inQuote = false;
                    }
                    continue;
                }
                else if (inQuote && c == '"')
                {
                    quoteCount++;
                    continue;
                }

                if (!inSquareBracket && !inBracket && !inQuote && c == splitChar)
                {
                    if (!string.IsNullOrEmpty(createdWord))
                    {
                        value.Add(createdWord);
                    }

                    createdWord = "";
                    continue;
                }
            }

            value.Add(createdWord);
            return value;
        }
    }
}