using System;
using System.Collections.Generic;
using System.Linq;
using Kostom.WhirlUSS.Util;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kostom.WhirlUSS
{
    [CustomEditor(typeof(StyleUtilities)), CanEditMultipleObjects]
    internal class StyleUtilitiesEditor : Editor
    {
        private SerializedProperty utilities;

        private void OnEnable()
        {
            utilities = serializedObject.FindProperty("utilities");
        }

        public override VisualElement CreateInspectorGUI()
        {
            var container = new VisualElement();
            var utilityProp = utilities.MakePropertyField();
            container.Add(utilityProp);
            return container;
        }
    }

    [CustomPropertyDrawer(typeof(Utility))]
    internal class UtilityDrawer : PropertyDrawer
    {
        static readonly Dictionary<string, bool> foldoutStates = new Dictionary<string, bool>();

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var selector = property.FindPropertyRelative("selector");
            var styleProperties = property.FindPropertyRelative("styleProperties");
            var selectorTF = new TextField() { isDelayed = true, label = selector.displayName, value = selector.stringValue };

            bool expanded = foldoutStates.ContainsKey(property.propertyPath) ? foldoutStates[property.propertyPath] : false;
            var container = new Foldout()
            {
                text = string.IsNullOrEmpty(selector.stringValue) ? property.displayName : selector.stringValue,
                value = expanded,
                style =
            {
                paddingTop = 5,
                paddingBottom = 5
            }
            };
            container.RegisterValueChangedCallback(evt =>
            {
                foldoutStates[property.propertyPath] = evt.newValue;
            });

            selectorTF.RegisterValueChangedCallback((x) =>
            {
                selector.stringValue = x.newValue;
                selector.serializedObject.ApplyModifiedProperties();
            });
            var selectorTE = selectorTF.Q(className: "unity-text-element");
            selectorTE.style.minWidth = 10;
            selectorTE.style.paddingRight = 0;
            selectorTE.style.marginRight = 5;
            container.Add(selectorTF);

            var selectorLabelContainer = new VisualElement
            {
                style =
            {
                flexDirection = FlexDirection.Row,
                flexGrow = 1,
                marginTop = 10
            }
            };
            var selectorContainer = new VisualElement()
            {
                style =
            {
                flexDirection = FlexDirection.Row,
                flexGrow = 1,
            }
            };


            //label
            var propLabel = new Label { text = "property", style = { width = 100 } };
            var valueLabel = new Label { text = "value", style = { flexGrow = 1f } };
            selectorLabelContainer.Add(propLabel);
            selectorLabelContainer.Add(new Label { text = " ", style = { unityTextAlign = TextAnchor.MiddleCenter, unityFontStyleAndWeight = FontStyle.Bold } });
            selectorLabelContainer.Add(valueLabel);

            //main
            var styleAdderBtn = new Button { text = "Add" };
            var styleAdderTFProp = new AutoComplete() {
                style = { width = 100 },
                autoCompleteValue = () => EditorHelper.UssProps.Keys.ToList()
            };
            var styleAdderTFVal = new AutoComplete() {
                style = { flexGrow = 1f },
                autoCompleteValue = () =>
                {
                    if (!string.IsNullOrEmpty(styleAdderTFProp.value) && EditorHelper.UssProps.ContainsKey(styleAdderTFProp.value))
                    {
                        return EditorHelper.UssProps[styleAdderTFProp.value];
                    }

                    return new List<string>();
                }
            };
            styleAdderBtn.RemoveRadius();
            styleAdderBtn.RemoveMargin();
            styleAdderTFProp.RemoveMargin();
            styleAdderTFVal.RemoveMargin();

            selectorContainer.Add(styleAdderTFProp);
            selectorContainer.Add(new Label { text = ":", style = { unityTextAlign = TextAnchor.MiddleCenter, unityFontStyleAndWeight = FontStyle.Bold } });
            selectorContainer.Add(styleAdderTFVal);
            selectorContainer.Add(styleAdderBtn);
            styleAdderBtn.clicked += () =>
            {
                styleAdderTFProp.CloseAutoComplete();
                if (string.IsNullOrEmpty(styleAdderTFProp.value) || string.IsNullOrEmpty(styleAdderTFVal.value)) return;
                styleProperties.InsertArrayElementAtIndex(styleProperties.arraySize);
                styleProperties.serializedObject.ApplyModifiedProperties();
                var element = styleProperties.GetArrayElementAtIndex(styleProperties.arraySize - 1);
                element.FindPropertyRelative("property").stringValue = styleAdderTFProp.value;
                element.FindPropertyRelative("value").stringValue = styleAdderTFVal.value;
                styleProperties.serializedObject.ApplyModifiedProperties();
            };

            container.Add(selectorLabelContainer);
            container.Add(selectorContainer);

            if (!string.IsNullOrEmpty(selector.stringValue) && styleProperties.arraySize > 0)
            {
                container.Add(new Label
                {
                    text = $".{selector.stringValue} {{",
                    style =
                {
                    marginTop = 10
                }
                });

                var styleClassBody = new VisualElement() { style = { marginLeft = 20 } };

                for (int i = 0; i < styleProperties.arraySize; i++)
                {
                    var elementContainer = new VisualElement { style = { flexDirection = FlexDirection.Row, flexGrow = 1 } };
                    elementContainer.Add(new PropertyField(styleProperties.GetArrayElementAtIndex(i)) { style = { flexGrow = 1 } });
                    var elementRemoveBtn = new Button { text = "x" };
                    elementContainer.Add(elementRemoveBtn);
                    elementRemoveBtn.RemoveRadius();
                    elementRemoveBtn.style.backgroundColor = Color.clear;
                    elementRemoveBtn.RemoveMargin();
                    elementRemoveBtn.AddBorder();
                    RegisterDeleteArray(elementRemoveBtn, i, styleProperties);

                    styleClassBody.Add(elementContainer);
                }

                container.Add(styleClassBody);
                container.Add(new Label
                {
                    text = "}"
                });
            }
            return container;

            void RegisterDeleteArray(Button btn, int index, SerializedProperty prop)
            {
                btn.clicked += () =>
                {
                    prop.DeleteArrayElementAtIndex(index);
                    prop.serializedObject.ApplyModifiedProperties();
                };
            }
        }
    }

    [CustomPropertyDrawer(typeof(StyleProperty))]
    internal class StyleDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            return EditorHelper.CreateStyleDrawerUI(property);
        }
    }

    [CustomPropertyDrawer(typeof(UtilityCombo))]
    internal class ApplyDrawer : PropertyDrawer
    {
        static readonly Dictionary<string, bool> applyFoldoutStates = new Dictionary<string, bool>();

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var selector = property.FindPropertyRelative("selector");
            var styles = property.FindPropertyRelative("utilities");

            bool expanded = applyFoldoutStates.ContainsKey(property.propertyPath) && applyFoldoutStates[property.propertyPath];
            var container = new Foldout()
            {
                text = string.IsNullOrEmpty(selector.stringValue) ? property.displayName : selector.stringValue,
                value = expanded,
                style =
            {
                paddingTop = 5,
                paddingBottom = 5
            }
            };
            container.RegisterValueChangedCallback(evt =>
            {
                applyFoldoutStates[property.propertyPath] = evt.newValue;
            });

            var selectorTF = new TextField() { isDelayed = true, label = selector.displayName, value = selector.stringValue };

            selectorTF.RegisterValueChangedCallback((x) =>
            {
                selector.stringValue = x.newValue;
                selector.serializedObject.ApplyModifiedProperties();
            });
            var selectorTE = selectorTF.Q(className: "unity-text-element");
            selectorTE.style.minWidth = 10;
            selectorTE.style.paddingRight = 0;
            selectorTE.style.marginRight = 5;
            container.Add(selectorTF);


            var selectorLabelContainer = new VisualElement
            {
                style =
            {
                flexDirection = FlexDirection.Row,
                flexGrow = 1,
                marginTop = 10
            }
            };
            var selectorContainer = new VisualElement()
            {
                style =
            {
                flexDirection = FlexDirection.Row,
                flexGrow = 1,
            }
            };

            //label
            var utilityLabel = new Label { text = "class utility", style = { width = 100 } };
            selectorLabelContainer.Add(utilityLabel);

            //main
            var styleAdderBtn = new Button { text = "Add" };
            var styleAdderUtilityTF = new AutoComplete() {
                autoCompleteValue = () => EditorHelper.BaseUtilities.ToList(),
                style = { flexGrow = 1 }
            };
            styleAdderBtn.RemoveRadius();
            styleAdderBtn.RemoveMargin();
            styleAdderUtilityTF.RemoveMargin();

            selectorContainer.Add(styleAdderUtilityTF);
            selectorContainer.Add(styleAdderBtn);
            styleAdderBtn.clicked += () =>
            {
                styleAdderUtilityTF.CloseAutoComplete();
                if (string.IsNullOrEmpty(styleAdderUtilityTF.value)) return;
                styles.InsertArrayElementAtIndex(styles.arraySize);
                styles.GetArrayElementAtIndex(styles.arraySize - 1).stringValue = styleAdderUtilityTF.value;
                styles.serializedObject.ApplyModifiedProperties();
            };

            container.Add(selectorLabelContainer);
            container.Add(selectorContainer);


            var stylesContainer = new VisualElement
            {
                style =
            {
                flexGrow = 1,
                flexWrap = Wrap.Wrap,
                flexDirection = FlexDirection.Row
            }
            };

            for (int i = 0; i < styles.arraySize; i++)
            {
                stylesContainer.Add(AddMargin(AddPadding(DrawPill(i, styles))));
            }

            container.Add(stylesContainer);
            return container;

            static VisualElement DrawPill(int index, SerializedProperty prop)
            {
                var container = new VisualElement
                {
                    style =
                {
                    flexDirection = FlexDirection.Row
                }
                };
                container.AddBorder();
                container.Add(new Label
                {
                    text = $"{prop.GetArrayElementAtIndex(index).stringValue}",
                    style =
                {
                    unityTextAlign = TextAnchor.MiddleCenter
                }
                });

                var btn = new Button
                {
                    text = "x",
                    style =
                {
                    backgroundColor = Color.clear
                }
                };
                btn.RemoveMargin();
                btn.RemoveRadius();
                btn.AddBorder();


                btn.clicked += () =>
                {
                    prop.DeleteArrayElementAtIndex(index);
                    prop.serializedObject.ApplyModifiedProperties();
                };

                container.Add(btn);
                return container;
            }
        }

        private static VisualElement AddPadding(VisualElement element)
        {
            element.style.paddingBottom = 5;
            element.style.paddingTop = 5;
            element.style.paddingRight = 5;
            element.style.paddingLeft = 5;

            return element;
        }

        private static VisualElement AddMargin(VisualElement element)
        {
            element.style.marginBottom = 2;
            element.style.marginTop = 2;
            element.style.marginRight = 2;
            element.style.marginLeft = 2;

            return element;
        }
    }

    internal class AutoComplete : TextField
    {
        VisualElement rootElement;
        ListView autoCompleteListElement;
        readonly string autoCompleteClass = "autocomplete-element";
        string previousWord;
        private int _index = 21;

        public Func<List<string>> autoCompleteValue;
        public List<string> suggestions = new List<string>();
        public AutoComplete()
        {
            autoCompleteListElement = new ListView
            {
                makeItem = () =>
                {
                    var btn = new Button();
                    btn.style.whiteSpace = WhiteSpace.Normal;
                    //btn.style.textOverflow = TextOverflow.Ellipsis;
                    EditorHelper.RemoveMargin(btn);
                    return btn;
                },
                bindItem = Bind,
                unbindItem = (ve, index) =>
                {
                    var btn = ve as Button;
                    btn.clickable = null;
                },
                virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
                style =
                {
                    position = Position.Absolute,
                    width = 200,
                    maxHeight = 400,
                    display = DisplayStyle.None
                }
            };
            autoCompleteListElement.focusable = false;
            autoCompleteListElement.AddToClassList(autoCompleteClass);
            RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
            RegisterCallback<ChangeEvent<string>>(OnInput);
            RegisterCallback<FocusInEvent>(OnFocusIn);
            RegisterCallback<FocusOutEvent>(OnFocusOut);
            previousWord = string.Empty;
        }

        ~AutoComplete()
        {
            UnregisterCallback<AttachToPanelEvent>(OnAttachToPanel);
            UnregisterCallback<ChangeEvent<string>>(OnInput);
            UnregisterCallback<FocusInEvent>(OnFocusIn);
            UnregisterCallback<FocusOutEvent>(OnFocusOut);
        }

        private void OnAttachToPanel(AttachToPanelEvent evt)
        {
            if (panel.visualTree.name.StartsWith("rootVisualContainer"))
            {
                if (rootElement != panel.visualTree)
                {
                    rootElement = panel.visualTree;
                    if (rootElement.Q<ListView>(className: autoCompleteClass) == null)
                        rootElement.Add(autoCompleteListElement);
                    else
                        autoCompleteListElement = rootElement.Q<ListView>(className: autoCompleteClass);
                }
            } else
            {
                foreach (var item in panel.visualTree.Children())
                {
                    if (item.name.StartsWith("rootVisualContainer"))
                    {
                        if (rootElement != item)
                        {
                            rootElement = item;
                            if (rootElement.Q<ListView>(className: autoCompleteClass) == null)
                                rootElement.Add(autoCompleteListElement);
                            else
                                autoCompleteListElement = rootElement.Q<ListView>(className: autoCompleteClass);
                        }
                        break;
                    }
                }
            }
        }

        private void OnInput(ChangeEvent<string> evt)
        {
            if (string.IsNullOrEmpty(evt.newValue))
            {
                autoCompleteListElement.style.display = DisplayStyle.None;
            }
            else if (autoCompleteListElement.resolvedStyle.display == DisplayStyle.None)
            {
                autoCompleteListElement.style.display = DisplayStyle.Flex;
            }


            Vector2 worldPos = this.LocalToWorld(Vector2.zero);
            Vector2 localPos = rootElement.WorldToLocal(worldPos);

            float aHeight = resolvedStyle.height;

            autoCompleteListElement.style.left = localPos.x;
            autoCompleteListElement.style.top = localPos.y + aHeight;
            autoCompleteListElement.style.width = resolvedStyle.width;
            (_index, _, _) = GetChangeSpan(previousWord, evt.newValue);
            Suggest(GetChangedWord(previousWord, evt.newValue));
            previousWord = evt.newValue;
        }

        private void OnFocusOut(FocusOutEvent evt)
        {
            schedule.Execute(() => autoCompleteListElement.style.display = DisplayStyle.None).ExecuteLater(500);
            //autoCompleteList.style.display = DisplayStyle.None;
        }

        private void OnFocusIn(FocusInEvent evt)
        {
            autoCompleteListElement.style.display = DisplayStyle.None;
            autoCompleteListElement.itemsSource = suggestions;
            autoCompleteListElement.bindItem = Bind;
            autoCompleteListElement.Rebuild();
        }

        private static string GetChangedWord(string original, string modified)
        {
            var origSpan = original.AsSpan();
            var modSpan = modified.AsSpan();

            if (origSpan.SequenceEqual(modSpan))
                return string.Empty;

            int start = 0;
            int endOriginal = origSpan.Length - 1;
            int endModified = modSpan.Length - 1;

            // Find start of difference
            while (start < origSpan.Length && start < modSpan.Length && origSpan[start] == modSpan[start])
                start++;

            // Find end of difference
            while (endOriginal >= start && endModified >= start && origSpan[endOriginal] == modSpan[endModified])
            {
                endOriginal--;
                endModified--;
            }

            // Find word boundaries in modSpan around 'start'
            int wordStart = start;
            int wordEnd = start;

            while (wordStart > 0 && modSpan[wordStart - 1] != ' ' && modSpan[wordStart - 1] != '\n')
                wordStart--;

            while (wordEnd < modSpan.Length && modSpan[wordEnd] != ' ' && modSpan[wordEnd] != '\n')
                wordEnd++;

            var changedWordSpan = modSpan.Slice(wordStart, wordEnd - wordStart);

            // Only allocate string once here
            return changedWordSpan.ToString();
        }

        private static string ReplaceWordAtIndex(string originalText, string suggestion, int endIndex)
        {
            // Safety check
            if (endIndex >= originalText.Length || endIndex < 0)
                return originalText;

            // Find the start index of the word by scanning backwards
            int startIndex = endIndex;
            while (startIndex > 0 && originalText[startIndex - 1] != '\n' && !char.IsWhiteSpace(originalText[startIndex - 1]))
                startIndex--;

            // Replace the word in-place
            string before = originalText.Substring(0, startIndex);
            string after = originalText.Substring(endIndex + 1); // +1 to skip past the current word
            return before + suggestion + after;
        }

        private static (int index, int lengthOriginal, int lengthModified) GetChangeSpan(string original, string modified)
        {
            int start = 0;
            int endOriginal = original.Length - 1;
            int endModified = modified.Length - 1;

            // Find the start of the change
            while (start <= endOriginal && start <= endModified && original[start] == modified[start])
                start++;

            // If they are completely the same
            if (start > endOriginal && start > endModified)
                return (-1, 0, 0);

            // Find the end of the change
            while (endOriginal >= start && endModified >= start && original[endOriginal] == modified[endModified])
            {
                endOriginal--;
                endModified--;
            }

            int lengthOriginal = endOriginal - start + 1;
            int lengthModified = endModified - start + 1;

            return (start, lengthOriginal, lengthModified);
        }

        private void Bind(VisualElement ve, int index)
        {
            (ve as Button).text = suggestions[index];

            (ve as Button).clicked += () =>
            {
                SetValueWithoutNotify(ReplaceWordAtIndex(previousWord, suggestions[index], _index));
                _index = -1;
                previousWord = value;
                autoCompleteListElement.style.display = DisplayStyle.None;
                //Focus();
            };
        }

        private void Suggest(string searchValue)
        {
            
            if (autoCompleteValue == null) return;

            var autoCompleteList = autoCompleteValue();
            autoCompleteListElement.Clear();
            suggestions.Clear();

            if (searchValue.Length == 0)
            {
                autoCompleteListElement.style.display = DisplayStyle.None;
                return;
            }

            var candidate = autoCompleteList;
            //var candidate = autoCompleteList.AsParallel().Where(w => w.ToLower().Contains(searchValue.ToLower())).ToList();
            //var candidate = autoCompleteList;//.AsParallel().Where(w => char.ToLower(w[0]) == char.ToLower(searchValue[0])).ToList();

            if (candidate.Count == 0)
            {
 
                autoCompleteListElement.style.display = DisplayStyle.None;
                return;
            }
            suggestions.Clear();

            suggestions.AddRange(candidate.AsParallel().Where(word => FuzzyMatch(searchValue, word)).ToList());

            if (suggestions.Count == 0 || suggestions.Count == 1 && suggestions[0] == searchValue)
            {
                autoCompleteListElement.style.display = DisplayStyle.None;
                autoCompleteListElement.Clear();
                autoCompleteListElement.Clear();
            }
            autoCompleteListElement.Rebuild();
        }

        private static bool FuzzyMatch(string input, string word)
        {
            int i = 0, j = 0;

            while (i < input.Length && j < word.Length)
            {
                if (char.ToLower(input[i]) == char.ToLower(word[j]))
                    i++;
                j++;
            }

            return i == input.Length;
        }

        public void CloseAutoComplete()
        {
            if (autoCompleteListElement == null) return;
            autoCompleteListElement.Clear();
            autoCompleteListElement.style.display = DisplayStyle.None;
        }
    }
}