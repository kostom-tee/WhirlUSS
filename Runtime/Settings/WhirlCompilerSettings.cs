using UnityEngine;
using System.Linq;
using UnityEngine.UIElements;

namespace Kostom.WhirlUSS
{
    [CreateAssetMenu(fileName = "CompilerSettings", menuName = "Kostom/Style/CompilerSettings")]
    public sealed class WhirlCompilerSettings : ScriptableObject
    {
        public PathPicker[] paths;
        public StyleSheet styleSheet;
        public StyleUtilityCombo[] utilityCombos;
        public StyleUtilities[] styleUtilities;
        public StyleComponent[] styleComponents;
        public ResponsiveBaseElement[] responsiveBaseElements;
        public string[] utilityWhitelist;

        public string[] GetPaths()
        {
            return paths.Select(x => x.path.Trim()).Distinct().ToArray();
        }
    }

    [System.Serializable]
    public class PathPicker
    {
        public string path = "Assets";
    }
}