
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Views.Units
{
    [Serializable]
    public sealed class UnitViewDefinition
    {
        [SerializeField] private int viewId;
        [SerializeField] private UnitView prefab;
        [Min(0)]
        [SerializeField] private int prewarmCount = 10;

        public int ViewId => viewId;
        public UnitView Prefab => prefab;
        public int PrewarmCount => prewarmCount;
    }

    [CreateAssetMenu(
        fileName = "UnitViewCatalog",
        menuName = "Game/Units/Unit View Catalog")]
    public sealed class UnitViewCatalog : ScriptableObject
    {
        [SerializeField]
        private List<UnitViewDefinition> definitions =
            new List<UnitViewDefinition>();

        public IReadOnlyList<UnitViewDefinition> Definitions =>
            definitions;
    }
}
