using System.Collections.Generic;

namespace Kostom.WhirlUSS
{
    public enum SupportedValueType
    {
        Color,
        Image,
        Position,
        UssVariable,
        Arbitrary,
    }

    public interface IUtilityRule
    {
        public abstract bool CanParse(string className);
        public abstract List<(string property, UssValue value)>? GetUssPropertyAndValue(string className);
        public abstract IReadOnlyList<SupportedValueType> SupportedTypes { get; }
    }
}