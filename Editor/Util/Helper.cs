using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kostom.WhirlUSS.Util
{
    public static class EditorHelper
    {
        static float unityVersion = -1;
        public static float UnityVersion
        {
            get
            {
                if (unityVersion == -1)
                {
                    string val = Application.unityVersion;
                    if (float.TryParse(val[..val.LastIndexOf(".")], out var value))
                    {
                        unityVersion = value;
                    }
                }
                return unityVersion;
            }
        }
        public static readonly IReadOnlyCollection<string> UnityColors = new string[]
        {
            "aliceblue",
            "antiquewhite",
            "aqua",
            "aquamarine",
            "azure",
            "beige",
            "bisque",
            "black",
            "blanchedalmond",
            "blue",
            "blueviolet",
            "brown",
            "burlywood",
            "cadetblue",
            "chartreuse",
            "chocolate",
            "coral",
            "cornflowerblue",
            "cornsilk",
            "crimson",
            "cyan",
            "darkblue",
            "darkcyan",
            "darkgoldenrod",
            "darkgray",
            "darkgreen",
            "darkgrey",
            "darkkhaki",
            "darkmagenta",
            "darkolivegreen",
            "darkorange",
            "darkorchid",
            "darkred",
            "darksalmon",
            "darkseagreen",
            "darkslateblue",
            "darkslategray",
            "darkslategrey",
            "darkturquoise",
            "darkviolet",
            "deeppink",
            "deepskyblue",
            "dimgray",
            "dimgrey",
            "dodgerblue",
            "firebrick",
            "floralwhite",
            "forestgreen",
            "gainsboro",
            "ghostwhite",
            "gold",
            "gray",
            "green",
            "goldenrod",
            "greenyellow",
            "grey",
            "honeydew",
            "hotpink",
            "indianred",
            "indigo",
            "ivory",
            "khaki",
            "lavender",
            "lavenderblush",
            "lawngreen",
            "lemonchiffon",
            "lightblue",
            "lightcoral",
            "lightcyan",
            "lightgoldenrodyellow",
            "lightgray",
            "lightgreen",
            "lightgrey",
            "lightpink",
            "lightsalmon",
            "lightseagreen",
            "lightskyblue",
            "lightslategray",
            "lightslategrey",
            "lightsteelblue",
            "lightyellow",
            "lime",
            "limegreen",
            "linen",
            "magenta",
            "maroon",
            "mediumaquamarine",
            "mediumblue",
            "mediumorchid",
            "mediumpurple",
            "mediumseagreen",
            "mediumslateblue",
            "mediumspringgreen",
            "mediumturquoise",
            "mediumvioletred",
            "midnightblue",
            "mintcream",
            "mistyrose",
            "moccasin",
            "navajowhite",
            "navy",
            "oldlace",
            "olive",
            "olivedrab",
            "orange",
            "orangered",
            "orchid",
            "palegoldenrod",
            "palegreen",
            "paleturquoise",
            "palevioletred",
            "papayawhip",
            "peachpuff",
            "peru",
            "pink",
            "plum",
            "powderblue",
            "purple",
            "rebeccapurple",
            "red",
            "rosybrown",
            "royalblue",
            "saddlebrown",
            "salmon",
            "sandybrown",
            "seagreen",
            "seashell",
            "sienna",
            "silver",
            "skyblue",
            "slateblue",
            "slategray",
            "slategrey",
            "snow",
            "springgreen",
            "steelblue",
            "tan",
            "teal",
            "thistle",
            "tomato",
            "transparent",
            "turquoise",
            "violet",
            "wheat",
            "white",
            "whitesmoke",
            "yellow",
            "yellowgreen",
        };
        public static readonly Dictionary<string, List<string>> UssProps = new Dictionary<string, List<string>>
        {
            {
                "align-content", new List<string>{ "flex-start", "flex-end", "center", "stretch" }
            },
            {
                "align-items", new List<string>{ "auto",  "flex-start", "flex-end", "center", "stretch" }
            },
            {
                "align-self", new List<string>{ "auto", "flex-start", "flex-end", "center", "stretch" }
            },
            {
                "all", new List<string>{ "initial" }
            },
            {
                "background-color", UnityColors.ToList()
            },
            {
                "background-image", new List<string>{}
            },
            {
                "background-position", new List<string>{ "top", "bottom", "left", "right", "center"}
            },
            {
                "background-position-x", new List<string>{ "left", "right", "center" }
            },
            {
                "background-position-y", new List<string>{ "top", "bottom", "center" }
            },
            {
                "background-repeat", new List<string>{ "repeat", "repeat-x", "repeat-y", "space","round","no-repeat","initial" }
            },
            {
                "background-size", new List<string>{"contain", "cover"}
            },
            {
                "border-bottom-color", UnityColors.ToList()
            },
            {
                "border-bottom-left-radius", new List<string>{}
            },
            {
                "border-bottom-right-radius", new List<string>{}
            },
            {
                "border-bottom-width", new List<string>{}
            },
            {
                "border-color", UnityColors.ToList()
            },
            {
                "border-left-color", UnityColors.ToList()
            },
            {
                "border-left-width", new List<string>{}
            },
            {
                "border-radius", new List<string>{}
            },
            {
                "border-right-color", UnityColors.ToList()
            },
            {
                "border-right-width", new List<string>{}
            },
            {
                "border-top-color", UnityColors.ToList()
            },
            {
                "border-top-left-radius", new List<string>{}
            },
            {
                "border-top-right-radius", new List<string>{}
            },
            {
                "border-top-width", new List<string>{}
            },
            {
                "border-width", new List<string>{}
            },
            {
                "bottom", new List<string>{}
            },
            {
                "color", UnityColors.ToList()
            },
            {
                "cursor", new List<string>{}
            },
            {
                "display", new List<string>{"flex", "none"}
            },
            {
                "filter", new List<string>{}
            },
            {
                "flex", new List<string>{"none"}
            },
            {
                "flex-basis", new List<string>{}
            },
            {
                "flex-direction", new List<string>{"row","row-reverse","column","column-reverse"}
            },
            {
                "flex-grow", new List<string>{}
            },
            {
                "flex-shrink", new List<string>{}
            },
            {
                "flex-wrap", new List<string>{"nowrap","wrap","wrap-reverse"}
            },
            {
                "font-size", new List<string>{}
            },
            {
                "height", new List<string>{}
            },
            {
                "justify-content", new List<string>{ "flex-start","flex-end","center","space-between", "space-around" }
            },
            {
                "left", new List<string>{}
            },
            {
                "letter-spacing", new List<string>{}
            },
            {
                "margin", new List<string>{}
            },
            {
                "margin-bottom", new List<string>{}
            },
            {
                "margin-left", new List<string>{}
            },
            {
                "margin-right", new List<string>{}
            },
            {
                "margin-top", new List<string>{}
            },
            {
                "max-height", new List<string>{}
            },
            {
                "max-width", new List<string>{}
            },
            {
                "min-height", new List<string>{}
            },
            {
                "min-width", new List<string>{}
            },
            {
                "opacity", new List<string>{}
            },
            {
                "overflow", new List<string>{"hidden","visible"}
            },
            {
                "padding", new List<string>{}
            },
            {
                "padding-bottom", new List<string>{}
            },
            {
                "padding-left", new List<string>{}
            },
            {
                "padding-right", new List<string>{}
            },
            {
                "padding-top", new List<string>{}
            },
            {
                "position", new List<string>{"absolute","relative"}
            },
            {
                "right", new List<string>{}
            },
            {
                "rotate", new List<string>{}
            },
            {
                "scale", new List<string>{}
            },
            {
                "text-overflow", new List<string>{"clip","ellipsis"}
            },
            {
                "text-shadow", new List<string>{}
            },
            {
                "top", new List<string>{}
            },
            {
                "transform-origin", new List<string>{}
            },
            {
                "transition", new List<string>{}
            },
            {
                "transition-delay", new List<string>{}
            },
            {
                "transition-duration", new List<string>{}
            },
            {
                "transition-property", new List<string>{}
            },
            {
                "transition-timing-function", new List<string>{}
            },
            {
                "translate", new List<string>{}
            },
            {
                "-unity-background-image-tint-color", UnityColors.ToList()
            },
            {
                "-unity-background-scale-mode", new List<string>{ "stretch-to-fill","scale-and-crop","scale-to-fit" }
            },
            {
                "-unity-editor-text-rendering-mode", new List<string>{}
            },
            {
                "-unity-font", new List<string>{}
            },
            {
                "-unity-font-definition", new List<string>{}
            },
            {
                "-unity-font-style", new List<string>{ "normal","italic ","bold","bold-and-italic" }
            },
            {
                "-unity-overflow-clip-box", new List<string>{"padding-box","content-box"}
            },
            {
                "-unity-paragraph-spacing", new List<string>{}
            },
            {
                "-unity-slice-bottom", new List<string>{}
            },
            {
                "-unity-slice-left", new List<string>{}
            },
            {
                "-unity-slice-right", new List<string>{}
            },
            {
                "-unity-slice-scale", new List<string>{}
            },
            {
                "-unity-slice-top", new List<string>{}
            },
            {
                "-unity-slice-type", new List<string>{"sliced","tilted"}
            },
            {
                "-unity-slice-align", new List<string>{}
            },
            {
                "-unity-text-auto-size", new List<string>{}
            },
            {
                "-unity-text-generator", new List<string>{"standard", "advanced"}
            },
            {
                "-unity-text-outline", new List<string>{ "upper-left","middle-left","lower-left","upper-center","middle-center","lower-center","upper-right","middle-right","lower-right" }
            },
            {
                "-unity-text-outline-color", UnityColors.ToList()
            },
            {
                "-unity-text-outline-width", new List<string>{}
            },
            {
                "-unity-text-overflow-position", new List<string>{ "start","middle","end" }
            },
            {
                "visibility", new List<string>{"visible","hidden"}
            },
            {
                "white-space", new List<string>{ "normal","nowrap","pre","pre-wrap" }
            },
            {
                "width", new List<string>{}
            },
            {
                "word-spacing", new List<string>{}
            }
        };
        public static readonly IReadOnlyCollection<string> BaseUtilities = new string[]
        {
            "aspect-square",
            "aspect-video",
            "aspect-auto",
            "aspect-",

            "columns-3xs",
            "columns-2xs",
            "columns-xs",
            "columns-sm",
            "columns-md",
            "columns-lg",
            "columns-xl",
            "columns-2xl",
            "columns-3xl",
            "columns-4xl",
            "columns-5xl",
            "columns-6xl",
            "columns-7xl",
            "columns-auto",
            "columns-",

            "flex",
            "hidden",

            "object-contain",
            "object-cover",
            "object-fill",
            "object-none",
            "object-scale-down",

            "object-top-left",
            "object-top",
            "object-top-right",
            "object-left",
            "object-center",
            "object-right",
            "object-bottom-left",
            "object-bottom",
            "object-bottom-right",
            "object-",

            "overflow-auto",
            "overflow-hidden",
            "overflow-visible",
            "overflow-scroll",

            "absolute",
            "relative",

            "top-px",
            "-top-px",
            "top-full",
            "-top-full",
            "top-auto",
            "-top-",
            "top-",


            "right-px",
            "-right-px",
            "right-full",
            "-right-full",
            "right-auto",
            "-right-",
            "right-",


            "bottom-px",
            "-bottom-px",
            "bottom-full",
            "-bottom-full",
            "bottom-auto",
            "-bottom-",
            "bottom-",


            "left-px",
            "-left-px",
            "left-full",
            "-left-full",
            "left-auto",
            "-left-",
            "left-",

            "visible",
            "invisible",
            "collapse",

            "basis-full",

            "basis-auto",
            "basis-3xs",
            "basis-2xs",
            "basis-xs",
            "basis-sm",
            "basis-md",
            "basis-lg",
            "basis-xl",
            "basis-2xl",
            "basis-3xl",
            "basis-4xl",
            "basis-5xl",
            "basis-6xl",
            "basis-7xl",
            "basis-",

            "flex-row",
            "flex-row-reverse",
            "flex-col",
            "flex-col-reverse",

            "flex-nowrap",
            "flex-wrap",
            "flex-wrap-reverse",

            "flex-auto",
            "flex-initial",
            "flex-none",
            "flex-",

            "grow",
            "grow-",

            "shrink",
            "shrink-",

            "grow",
            "grow-",

            "justify-start",
            "justify-end",
            "justify-center",
            "justify-between",
            "justify-around",

            "content-center",
            "content-start",
            "content-end",
            "content-stretch",

            "items-start",
            "items-end",
            "items-center",
            "items-auto",
            "items-stretch",

            "self-auto",
            "self-start",
            "self-end",
            "self-center",
            "self-stretch",

            "p-px",
            "p-",
            "px-px",
            "px-",
            "py-px",
            "py-",
            "pt-px",
            "pt-",
            "pr-px",
            "pr-",
            "pb-px",
            "pb-",
            "pl-px",
            "pl-",


            "m-px",
            "-m-px",
            "m-",
            "-m-",
            "mx-px",
            "-mx-px",
            "mx-",
            "-mx-",
            "my-px",
            "-my-px",
            "my-",
            "-my-",
            "mt-px",
            "-mt-px",
            "mt-",
            "-mt-",
            "mr-px",
            "-mr-px",
            "mr-",
            "-mr-",
            "mb-px",
            "-mb-px",
            "mb-",
            "-mb-",
            "ml-px",
            "-ml-px",
            "ml-",
            "-ml-",

            "w-",
            "w-3xs",
            "w-2xs",
            "w-xs",
            "w-sm",
            "w-md",
            "w-lg",
            "w-xl",
            "w-2xl",
            "w-3xl",
            "w-4xl",
            "w-5xl",
            "w-6xl",
            "w-7xl",
            "w-auto",
            "w-px",
            "w-full",

            "size-",
            "size-auto",
            "size-px",
            "size-full",

            "min-w-",
            "min-w-3xs",
            "min-w-2xs",
            "min-w-xs",
            "min-w-sm",
            "min-w-md",
            "min-w-lg",
            "min-w-auto",
            "min-w-xl",
            "min-w-2xl",
            "min-w-3xl",
            "min-w-4xl",
            "min-w-5xl",
            "min-w-6xl",
            "min-w-7xl",
            "min-w-px",
            "min-w-full",

            "max-w-",
            "max-w-3xs",
            "max-w-2xs",
            "max-w-xs",
            "max-w-sm",
            "max-w-md",
            "max-w-lg",
            "max-w-xl",
            "max-w-2xl",
            "max-w-3xl",
            "max-w-4xl",
            "max-w-5xl",
            "max-w-6xl",
            "max-w-7xl",
            "max-w-px",

            "h-",
            "h-auto",
            "h-px",
            "h-full",
            "h-screen",

            "min-h-",
            "min-h-px",
            "min-h-full",

            "max-h-",
            "max-h-px",
            "max-h-full",

            "text-",
            "text-xs",
            "text-sm",
            "text-base",
            "text-lg",
            "text-xl",
            "text-2xl",
            "text-3xl",
            "text-4xl",
            "text-5xl",
            "text-6xl",
            "text-7xl",
            "text-8xl",
            "text-9xl",

            "italic",
            "not-italic",

            "font-normal",
            "font-medium",
            "font-semibold",
            "font-bold",
            "font-extrabold",
            "font-black",

            "tracking-",
            "tracking-tighter",
            "tracking-tight",
            "tracking-normal",
            "tracking-wide",
            "tracking-wider",
            "tracking-widest",

            "text-left",
            "text-center",
            "text-right",
            "text-start",
            "text-end",

            "truncate",
            "text-ellipsis",
            "text-clip",


            "whitespace-normal",
            "whitespace-nowrap",
            "whitespace-pre",
            "whitespace-pre-wrap",

            "bg-none",

            "bg-top-left",
            "bg-top",
            "bg-top-right",
            "bg-left",
            "bg-center",
            "bg-right",
            "bg-bottom-left",
            "bg-bottom",
            "bg-bottom-right",

            "bg-repeat",
            "bg-repeat-x",
            "bg-repeat-y",
            "bg-repeat-space",
            "bg-repeat-round",
            "bg-no-repeat",

            "bg-auto",
            "bg-cover",
            "bg-contain",

            "bg-",
            "bg-position-",
            "bg-size-",

            "rounded-xs",
            "rounded-sm",
            "rounded-md",
            "rounded-lg",
            "rounded-xl",
            "rounded-2xl",
            "rounded-3xl",
            "rounded-4xl",
            "rounded-none",
            "rounded-full",
            "rounded-t-xs",
            "rounded-t-sm",
            "rounded-t-md",
            "rounded-t-lg",
            "rounded-t-xl",
            "rounded-t-2xl",
            "rounded-t-3xl",
            "rounded-t-4xl",
            "rounded-t-none",
            "rounded-t-full",
            "rounded-r-xs",
            "rounded-r-sm",
            "rounded-r-md",
            "rounded-r-lg",
            "rounded-r-xl",
            "rounded-r-2xl",
            "rounded-r-3xl",
            "rounded-r-4xl",
            "rounded-r-none",
            "rounded-r-full",
            "rounded-b-xs",
            "rounded-b-sm",
            "rounded-b-md",
            "rounded-b-lg",
            "rounded-b-xl",
            "rounded-b-2xl",
            "rounded-b-3xl",
            "rounded-b-4xl",
            "rounded-b-none",
            "rounded-b-full",
            "rounded-l-xs",
            "rounded-l-sm",
            "rounded-l-md",
            "rounded-l-lg",
            "rounded-l-xl",
            "rounded-l-2xl",
            "rounded-l-3xl",
            "rounded-l-4xl",
            "rounded-l-none",
            "rounded-l-full",
            "rounded-tl-xs",
            "rounded-tl-sm",
            "rounded-tl-md",
            "rounded-tl-lg",
            "rounded-tl-xl",
            "rounded-tl-2xl",
            "rounded-tl-3xl",
            "rounded-tl-4xl",
            "rounded-tl-none",
            "rounded-tl-full",
            "rounded-tr-xs",
            "rounded-tr-sm",
            "rounded-tr-md",
            "rounded-tr-lg",
            "rounded-tr-xl",
            "rounded-tr-2xl",
            "rounded-tr-3xl",
            "rounded-tr-4xl",
            "rounded-tr-none",
            "rounded-tr-full",
            "rounded-br-xs",
            "rounded-br-sm",
            "rounded-br-md",
            "rounded-br-lg",
            "rounded-br-xl",
            "rounded-br-2xl",
            "rounded-br-3xl",
            "rounded-br-4xl",
            "rounded-br-none",
            "rounded-br-full",
            "rounded-bl-xs",
            "rounded-bl-sm",
            "rounded-bl-md",
            "rounded-bl-lg",
            "rounded-bl-xl",
            "rounded-bl-2xl",
            "rounded-bl-3xl",
            "rounded-bl-4xl",
            "rounded-bl-none",
            "rounded-bl-full",

            "border",
            "border-x",
            "border-y",
            "border-t",
            "border-r",
            "border-b",
            "border-l",

            "border-x-",
            "border-y-",
            "border-t-",
            "border-r-",
            "border-b-",
            "border-l-",
            "border-",
            "rounded-t-",
            "rounded-r-",
            "rounded-b-",
            "rounded-l-",
            "rounded-tl-",
            "rounded-tr-",
            "rounded-bl-",
            "rounded-br-",
            "rounded-",
            "text-shadow-xs",
            "text-shadow-2xs",
            "text-shadow-sm",
            "text-shadow-md",
            "text-shadow-lg",
            "text-shadow-none",
            "text-shadow-",

            "opacity-",
            "filter-none",
            "blur-xs",
            "blur-sm",
            "blur-md",
            "blur-lg",
            "blur-xl",
            "blur-2xl",
            "blur-3xl",
            "blur-none",
            "grayscale",
            "invert",
            "sepia",
            "sepia-",
            "saturate-",
            "invert-",
            "hue-rotate-",
            "-hue-rotate-",
            "grayscale-",
            "contrast-",
            "brightness-",
            "blur-",
            "filter-",
            "transition",
            "transition-all",
            "transition-colors",
            "transition-opacity",
            "transition-shadow",
            "transition-transform",
            "transition-none",
            "transition-normal",
            "transition-discrete",
            "duration-initial",
            "ease-linear",
            "ease-in",
            "ease-out",
            "ease-in-out",
            "ease-initial",
            "delay-",
            "ease-",
            "duration-",
            "transition-",
            "rotate-none",
            "scale-none",
            "origin-center",
            "origin-top",
            "origin-top-right",
            "origin-right",
            "origin-bottom-right",
            "origin-bottom",
            "origin-bottom-left",
            "origin-left",
            "origin-top-left",
            "translate-none",
            "translate-full",
            "-translate-full",
            "translate-px",
            "-translate-px",
            "origin-",
            "translate-",
            "-translate-",
            "scale-",
            "-scale-",
            "-rotate-",
            "rotate-"
        };

        public static ListView MakePropertyField(this SerializedProperty property, bool canAdd = true)
        {
            var listView = new ListView()
            {
                makeItem = MakeItem,
                unbindItem = (ve, _) =>
                {
                    var propertyField = (PropertyField)ve.ElementAt(0);
                    var btn = (Button)ve.ElementAt(1);
                    btn.clickable = null;
                    propertyField.Unbind();
                },
                showBorder = true,
                reorderable = true,
                showFoldoutHeader = true,
                reorderMode = ListViewReorderMode.Animated,
                virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
                selectionType = SelectionType.Multiple,
                showBoundCollectionSize = false,
            };
            listView.BindProperty(property);
            listView.showBorder = true;
            var action = listView.MakeHeader(property, canAdd);

            SetBind(listView, property, action);
            return listView;
        }

        public static (ListView element, Action action) MakePropertyFieldWithUpdateAction(this SerializedProperty property, bool canAdd = true, bool canRemove = true)
        {
            var listView = new ListView()
            {
                makeItem = MakeItem,
                unbindItem = (ve, _) =>
                {
                    var propertyField = (PropertyField)ve.ElementAt(0);
                    var btn = (Button)ve.ElementAt(1);
                    btn.clickable = null;
                    propertyField.Unbind();
                },
                showBorder = true,
                reorderable = true,
                showFoldoutHeader = true,
                reorderMode = ListViewReorderMode.Animated,
                virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
                selectionType = SelectionType.Multiple,
                showBoundCollectionSize = false,
            };

            listView.BindProperty(property);
            listView.showBorder = true;
            var action = listView.MakeHeader(property, canAdd);
            listView.bindItem = (ve, index) =>
            {
                var propertyField = (PropertyField)ve.ElementAt(0);
                var btn = (Button)ve.ElementAt(1);

                if (!canRemove)
                {
                    btn.style.display = DisplayStyle.None;
                    propertyField.style.height = 25;
                }
                else
                {
                    btn.clicked += () =>
                    {
                        property.serializedObject.Update();
                        property.DeleteArrayElementAtIndex(index);
                        property.serializedObject.ApplyModifiedProperties();
                        action?.Invoke();
                    };
                }

                var prop = property.GetArrayElementAtIndex(index);
                propertyField.BindProperty(prop);
                propertyField.ElementAt(0).style.flexGrow = 1;
                propertyField.schedule.Execute(() =>
                {
                    if ((index % 2) == 0)
                    {
                        propertyField.parent.parent.parent.style.backgroundColor = Color.clear;
                    }
                    else
                    {
                        ColorUtility.TryParseHtmlString("#2C2C2C", out var _col);
                        propertyField.parent.parent.parent.style.backgroundColor = _col;
                    }
                });
            };
            listView.style.maxHeight = 400;

            return (listView, action);
        }

        public static void SetBind(ListView listView, SerializedProperty property, Action action)
        {
            listView.bindItem = (ve, index) =>
            {
                var propertyField = (PropertyField)ve.ElementAt(0);
                var btn = (Button)ve.ElementAt(1);
                btn.clicked += () =>
                {
                    property.serializedObject.Update();
                    property.DeleteArrayElementAtIndex(index);
                    property.serializedObject.ApplyModifiedProperties();
                    action?.Invoke();
                };

                var prop = property.GetArrayElementAtIndex(index);
                propertyField.BindProperty(prop);
                propertyField.ElementAt(0).style.flexGrow = 1;
                propertyField.schedule.Execute(() =>
                {
                    if ((index % 2) == 0)
                    {
                        propertyField.parent.parent.parent.style.backgroundColor = Color.clear;
                    }
                    else
                    {
                        UnityEngine.ColorUtility.TryParseHtmlString("#2C2C2C", out var _col);
                        propertyField.parent.parent.parent.style.backgroundColor = _col;
                    }
                });
            };
        }

        public static VisualElement CreateStyleDrawerUI(SerializedProperty property)
        {
            var container = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    flexGrow = 1,
                    alignItems = Align.Center
                }
            };

            var _property = property.FindPropertyRelative("property");
            var value = property.FindPropertyRelative("value");

            container.Add(new Label { text = _property.stringValue, style = { paddingLeft = 0, paddingRight = 0 } });
            container.Add(new Label { text = ":", style = { unityTextAlign = TextAnchor.MiddleCenter, unityFontStyleAndWeight = FontStyle.Bold, paddingLeft = 2, paddingRight = 2 } });
            container.Add(new Label { text = value.stringValue, style = { paddingLeft = 0, paddingRight = 0, marginLeft = 2 } });
            container.Add(new Label { text = ";", style = { unityTextAlign = TextAnchor.MiddleCenter, unityFontStyleAndWeight = FontStyle.Bold, paddingLeft = 0, paddingRight = 0 } });
            return container;
        }

        private static VisualElement MakeItem()
        {
            var mainCont = new VisualElement()
            {
                style =
            {
                flexGrow = 1,
                flexDirection = FlexDirection.Row,
            }
            };
            var container = new PropertyField
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    flexGrow = 1,
                    paddingLeft = 10,
                    paddingRight = 10,
                },
            };
            mainCont.Add(container);

            var btn = new Button { text = "x" };
            btn.style.alignSelf = Align.Center;
            btn.style.backgroundColor = Color.clear;
            RemoveRadius(btn);
            RemoveBorder(btn);
            AddBorder(btn);
            mainCont.Add(btn);
            return mainCont;
        }

        private static Action MakeHeader(this ListView listView, SerializedProperty listProp, bool canAdd)
        {
            var headerContainer = listView.Q<VisualElement>(className: "unity-base-field__input");
            var toggle = listView.Q<Toggle>(className: "unity-base-field");
            var scrollView = listView.Q(className: "unity-scroll-view");

            toggle.style.backgroundColor = Color.clear;

            var container = new VisualElement();
            container.style.flexDirection = FlexDirection.Row;
            container.style.justifyContent = Justify.SpaceBetween;
            container.style.flexGrow = 1;
            container.style.alignItems = Align.Center;
            container.style.backgroundColor = Color.clear;
            container.style.minHeight = 20;

            AddBorder(headerContainer);

            var itemCount = new Label
            {
                text = $"{listProp.arraySize} items"
            };

            container.Add(new Label(listProp.displayName));
            container.Add(itemCount);
            headerContainer.Add(container);

            RemoveBorder(scrollView);


            AddBorder(scrollView);
            RemoveRadius(scrollView);
            scrollView.style.borderTopWidth = 0;

            if (canAdd)
            {
                container.style.minHeight = StyleKeyword.Null;
                var addBtn = new Button()
                {
                    text = "+",
                    style =
                    {
                        width = 24,
                        height = 24,
                        alignItems = Align.Center,
                        justifyContent = Justify.Center,
                        paddingBottom = 0,
                        paddingTop = 0,
                        paddingLeft = 0,
                        paddingRight = 0,
                        marginBottom = 0,
                        marginLeft = 0,
                        marginTop = 0,
                        marginRight = 0,
                        backgroundColor = Color.clear,
                        borderBottomLeftRadius = 0,
                        borderBottomRightRadius = 0,
                        borderTopLeftRadius = 0,
                        borderTopRightRadius = 0
                    }
                };

                RemoveBorder(addBtn);
                addBtn.style.borderLeftColor = Color.black;
                addBtn.style.borderLeftWidth = 1;
                headerContainer.Add(addBtn);

                addBtn.clicked += () =>
                {
                    int newIndex = listProp.arraySize;
                    listProp.InsertArrayElementAtIndex(newIndex);
                    listProp.serializedObject.ApplyModifiedProperties();
                    itemCount.text = $"{listProp.arraySize} items";
                    listView.Rebuild();
                };
            }

            RemovePadding(scrollView);
            return () =>
            {
                itemCount.text = $"{listProp.arraySize} items";
            };
        }

        public static void AddBorder(this VisualElement element)
        {
            element.style.borderTopWidth = 1;
            element.style.borderBottomWidth = 1;
            element.style.borderRightWidth = 1;
            element.style.borderLeftWidth = 1;

            element.style.borderBottomColor = Color.black;
            element.style.borderTopColor = Color.black;
            element.style.borderRightColor = Color.black;
            element.style.borderLeftColor = Color.black;
        }

        private static void RemoveBorder(VisualElement element)
        {
            element.style.borderTopWidth = 0;
            element.style.borderBottomWidth = 0;
            element.style.borderRightWidth = 0;
            element.style.borderLeftWidth = 0;
        }

        public static void RemovePadding(this VisualElement element)
        {
            element.style.paddingBottom = 0;
            element.style.paddingLeft = 0;
            element.style.paddingRight = 0;
            element.style.paddingTop = 0;
        }

        public static void RemoveMargin(this VisualElement element)
        {
            element.style.marginBottom = 0;
            element.style.marginLeft = 0;
            element.style.marginRight = 0;
            element.style.marginTop = 0;
        }

        public static void RemoveRadius(this VisualElement element)
        {
            element.style.borderTopLeftRadius = 0;
            element.style.borderBottomLeftRadius = 0;
            element.style.borderTopRightRadius = 0;
            element.style.borderBottomRightRadius = 0;
        }

        internal static void InitializeResponsive(VisualElement element, WhirlCompilerSettings settings)
        {
            var window = ResponsiveStylesheetEditorManager.GetParent(element);
            if (window == null) return;
            ResponsiveStylesheetEditorManager.AddAndInitialize(window, settings);
        }

        public static WhirlCompilerSettings[] GetAllWhirlSettings => ProcessFile.WhirlCompilerSettings;
    }
}

