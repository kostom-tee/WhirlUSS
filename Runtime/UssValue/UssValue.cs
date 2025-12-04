using System;

namespace Kostom.WhirlUSS
{
    public abstract class UssValue
    {
        public abstract string Render();
    }

    public class StaticValue : UssValue
    {
        private readonly string _value;
        public StaticValue(string value) => _value = value;
        public override string Render() => _value;
    }

    public class UssVariableValue : UssValue
    {
        private readonly string _variableName;
        public UssVariableValue(string variableName) => _variableName = variableName;
        public override string Render() => $"var({_variableName})";
    }

    public class ArbitraryValue : UssValue
    {
        private readonly string _value;
        public ArbitraryValue(string value) => _value = value;
        public override string Render() => _value;
    }

    public static class UssValueParser
    {
        public static UssValue Parse(string input)
        {
            if (input.StartsWith("(") && input.EndsWith(")"))
            {
                var inside = input[1..^1];
                if (inside.StartsWith("--") || (inside.Contains(':') && inside.Split(':', StringSplitOptions.RemoveEmptyEntries)[1].StartsWith("--")))
                    return new UssVariableValue(inside);
                return new StaticValue(inside);
            }

            if (input.StartsWith("[") && input.EndsWith("]"))
            {
                var inside = input[1..^1];
                return new ArbitraryValue(inside);
            }

            return new StaticValue(input);
        }
    }

}