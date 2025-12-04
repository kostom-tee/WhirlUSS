using System.Collections.Generic;
using UnityEngine;

namespace Kostom.WhirlUSS
{
    public class GapCustomUtility : ICustomUtility
	{
        public bool CanParse(string className)
        {
            return
                className == "gap" ||
                className == "gap-x" ||
                className == "gap-y" ||
                className.StartsWith("gap-");
        }

        public List<StyleProperty>[]? GetUssPropertyAndValue(string className)
        {
            string suffix;
            if(className == "gap")
            {
                return new List<StyleProperty>[]
                {
                    new List<StyleProperty>
                    {
                        new StyleProperty
                        {
                            property = "margin-right",
                            value = $"1px"
                        }
                    },
                    new List<StyleProperty>
                    {
                        new StyleProperty
                        {
                            property = "margin-bottom",
                            value = $"1px"
                        }
                    }
                };
            }
            else if(className == "gap-x")
            {
                return new List<StyleProperty>[]
                {
                    new List<StyleProperty>
                    {
                        new StyleProperty
                        {
                            property = "margin-right",
                            value = $"1px"
                        }
                    }
                };
            }
            else if (className == "gap-y")
            {
                return new List<StyleProperty>[]
                {
                    new List<StyleProperty>
                    {
                        new StyleProperty
                        {
                            property = "margin-bottom",
                            value = $"1px"
                        }
                    }
                };
            }

            if (className.StartsWith("gap-x-"))
            {
                suffix = className["gap-x-".Length..];

                if (float.TryParse(suffix, out var val)) {
                    return new List<StyleProperty>[]
                    {
                        new List<StyleProperty>
                        {
                            new StyleProperty
                            {
                                property = "margin-right",
                                value = $"{val * WhirlManager.DefaultSpacing}px"
                            }
                        }
                    };
                }
            }
            else if (className.StartsWith("gap-y-"))
            {
                suffix = className["gap-y-".Length..];
                if (float.TryParse(suffix, out var val))
                {
                    return new List<StyleProperty>[]
                    {
                        new List<StyleProperty>
                        {
                            new StyleProperty
                            {
                                property = "margin-bottom",
                                value = $"{val * WhirlManager.DefaultSpacing}px"
                            }
                        }
                    };
                }
            }
            else if (className.StartsWith("gap-"))
            {
                suffix = className["gap-".Length..];
                if (float.TryParse(suffix, out var val))
                {
                    return new List<StyleProperty>[]
                    {
                        new List<StyleProperty>
                        {
                            new StyleProperty
                            {
                                property = "margin-right",
                                value = $"{val * WhirlManager.DefaultSpacing}px"
                            }
                        },
                        new List<StyleProperty>
                        {
                            new StyleProperty
                            {
                                property = "margin-bottom",
                                value = $"{val * WhirlManager.DefaultSpacing}px"
                            }
                        }
                    };
                }
            }

            return null;
        }

        public string[]? AdditionalUtilityName(string className)
        {
            if (className == "gap")
            {
                return new string[2] { $"> .child-gap-x", $"> .child-gap-y" };
            }
            else if (className == "gap-x")
            {
                return new string[] { $"> .child-gap-x" };
            }
            else if (className == "gap-y")
            {
                return new string[] { $"> .child-gap-y" };
            }

            if (className.StartsWith("gap-x-") || className.StartsWith("gap-y-"))
            {
                return new string[] { $"> .child-gap-{className["gap-".Length..]}" };
            }
            else if (className.StartsWith("gap-"))
            {
                return new string[2] {
                    $"> .child-gap-x-{className["gap-".Length..]}",
                    $"> .child-gap-y-{className["gap-".Length..]}",
                };
            }
            return null;
        }
    }
}

