using System.Collections.Generic;

namespace Kostom.WhirlUSS
{
    public interface ICustomUtility
    {
        public abstract bool CanParse(string className);
        public abstract List<StyleProperty>[]? GetUssPropertyAndValue(string className);
        public virtual string[]? AdditionalUtilityName(string className) { return null; }
    }
}

