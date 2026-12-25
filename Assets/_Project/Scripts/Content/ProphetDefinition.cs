using UnityEngine;

namespace AyatTales.Content
{
    /// <summary>
    /// A Prophet as referred to in game content. Intentionally holds no visual data:
    /// Prophets are never depicted, silhouetted or represented by any image.
    /// </summary>
    [CreateAssetMenu(menuName = "Ayat & Tales/Prophet", fileName = "Prophet_")]
    public sealed class ProphetDefinition : ScriptableObject
    {
        public string prophetId;
        public LocalizedText displayName;

        [Tooltip("Honorific shown after the name, e.g. عليه السلام.")]
        public LocalizedText honorific;
    }
}
