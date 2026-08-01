using UnityEngine;

namespace ZombieBattles.Data
{
    [CreateAssetMenu(menuName = "ZombieBattles/Legacy JSON Reference")]
    public sealed class LegacyJsonReference : ScriptableObject
    {
        [SerializeField] private TextAsset source;
        [SerializeField] private string inferredPurpose;
        [TextArea(3, 8)]
        [SerializeField] private string notes;

        public TextAsset Source => source;
        public string InferredPurpose => inferredPurpose;
        public string Notes => notes;
    }
}
