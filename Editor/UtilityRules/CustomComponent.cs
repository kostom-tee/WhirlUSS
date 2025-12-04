using System;
using System.Collections.Generic;
using System.Linq;

namespace Kostom.WhirlUSS
{
    internal class CustomComponent : IUtilityRule
    {
        public IReadOnlyList<SupportedValueType> SupportedTypes => throw new NotImplementedException();

        public bool CanParse(string className)
        {
            return ProcessFile.CustomComponent.ContainsKey(className);
        }

        public List<(string property, UssValue value)>? GetUssPropertyAndValue(string className)
        {
            if (ProcessFile.CustomComponent.ContainsKey(className))
            {
                List<(string property, UssValue value)> values = new List<(string, UssValue)>();

                foreach (var item in ProcessFile.CustomComponent[className].utilities)
                {
                    var val = ClassParser.ParseAndGetPropertyAndValue(item);
                    if (val == null) continue;
                    values.AddRange(val);
                }

                if (values.Count > 0)
                {
                    return values;
                }
            }
            return null;
        }

        public List<(string property, UssValue value)>? GetUssPropertyAndValueNoSelector(string className)
        {
            if (ProcessFile.CustomComponent.ContainsKey(className))
            {
                List<(string property, UssValue value)> values = new List<(string, UssValue)>();

                foreach (var item in ProcessFile.CustomComponent[className].utilities)
                {
                    if (item.Contains(':')) continue;


                    var val = ClassParser.ParseAndGetPropertyAndValue(item);
                    if (val == null) continue;
                    values.AddRange(val);
                }

                if (values.Count > 0)
                {
                    return values;
                }
            }
            return null;
        }

        public Dictionary<List<StatePrefix>, List<(string, UssValue)>>? GetUssPropertyAndValueWithSelector(string className)
        {
            Dictionary<List<StatePrefix>, List<(string, UssValue)>> val = new Dictionary<List<StatePrefix>, List<(string, UssValue)>>();

            if (ProcessFile.CustomComponent.ContainsKey(className))
            {
                foreach (var item in ProcessFile.CustomComponent[className].utilities)
                {
                    if (!item.Contains(':')) continue;

                    var (prefixes, baseClass) = ClassParser.ParsePrefixes(item);
                    if (!prefixes.Any()) continue;

                    var value = ClassParser.ParseAndGetPropertyAndValue(baseClass);
                    if (value == null) continue;

                    if (val.Count == 0)
                    {
                        val.Add(prefixes, value);
                    }
                    else
                    {
                        var result = ExistsInListOfLists(val.Keys.ToList(), prefixes);

                        if (result.Any())
                        {
                            if (!val.ContainsKey(result[0])) continue;

                            if (val.TryGetValue(result[0], out var res))
                            {
                                res.AddRange(value);
                            }
                        }
                        else
                        {
                            val.Add(prefixes, value);
                        }
                    }
                }
            }

            return val.Count == 0 ? null : val;
        }

        public Dictionary<string, List<string>>? GetCustomUtilityNoSelector(string className)
        {
            if (!ProcessFile.CustomComponent.ContainsKey(className)) return null;

            Dictionary<string, List<string>> values = new Dictionary<string, List<string>>();

            foreach (var item in ProcessFile.CustomComponent[className].utilities)
            {
                if (item.Contains(':')) continue;

                var val = ClassParser.GetCustomUtility(item);
                var addNames = val?.AdditionalUtilityName(item);
                var properties = val?.GetUssPropertyAndValue(item);

                if (val == null || addNames == null || properties == null) continue;

                for (int i = 0; i < properties.Length; i++)
                {
                    if (i >= addNames.Length) break;
                    if (properties[i].Count == 0) continue;
                    if (values.ContainsKey(addNames[i])) continue;

                    List<string> tempValues = new List<string>();

                    foreach (var prop in properties[i])
                    {
                        if (prop == null) continue;
                        tempValues.Add($"{prop.property}: {prop.value}");
                    }

                    values.Add(addNames[i], tempValues);
                }
            }

            return values.Any() ? values : null;
        }

        public Dictionary<string, List<string>>? GetCustomUtilityWithSelector(string className)
        {
            if (!ProcessFile.CustomComponent.ContainsKey(className)) return null;

            Dictionary<string, List<string>> values = new Dictionary<string, List<string>>();

            foreach (var item in ProcessFile.CustomComponent[className].utilities)
            {
                if (!item.Contains(':')) continue;
                var (prefixes, baseClass) = ClassParser.ParsePrefixes(item);

                var val = ClassParser.GetCustomUtility(baseClass);
                var addNames = val?.AdditionalUtilityName(baseClass);
                var properties = val?.GetUssPropertyAndValue(baseClass);

                if (val == null || addNames == null || properties == null) continue;

                for (int i = 0; i < properties.Length; i++)
                {
                    if (i >= addNames.Length) break;
                    if (properties[i].Count == 0) continue;
                    var selector = ClassParser.BuildSelector(className, prefixes, addNames[i]);

                    if (values.ContainsKey(selector)) continue;

                    List<string> tempValues = new List<string>();

                    foreach (var prop in properties[i])
                    {
                        if (prop == null) continue;
                        tempValues.Add($"{prop.property}: {prop.value}");
                    }

                    values.Add(selector, tempValues);
                }
            }

            return values.Any() ? values : null;
        }

        private List<List<StatePrefix>> ExistsInListOfLists(List<List<StatePrefix>> listOfLists, List<StatePrefix> target)
        {
            var normalizedTarget = target.OrderBy(x => x.Value).ToList();
            List<List<StatePrefix>> result = new List<List<StatePrefix>>();

            foreach (var item in listOfLists)
            {
                var _item = item.OrderBy(x => x.Value).ToList();

                if (_item.Count == normalizedTarget.Count)
                {
                    bool same = true;
                    for (int i = 0; i < _item.Count; i++)
                    {
                        if (_item[i].Value != normalizedTarget[i].Value || _item[i].Type != normalizedTarget[i].Type)
                        {
                            same = false;
                            break;
                        }
                    }

                    if (same)
                    {
                        result.Add(item);
                        //only need 1 to match
                        break;
                    }
                }
            }

            return result;
        }
    }
}