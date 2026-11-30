using UnityEngine;
using UnityEngine.UI;

public sealed class Inventory : MonoBehaviour
{
    public enum Item { ReplacementLinkage }

    [SerializeField] private Text partsLabel;

    private bool hasReplacementLinkage;

    private void Awake() => RefreshReadout();

    public bool Contains(Item item) => item == Item.ReplacementLinkage && hasReplacementLinkage;

    internal bool TryAdd(Item item)
    {
        if (item != Item.ReplacementLinkage || hasReplacementLinkage) return false;
        hasReplacementLinkage = true;
        return true;
    }

    internal void RefreshReadout()
    {
        if (partsLabel != null)
            partsLabel.text = hasReplacementLinkage ? "Parts: Replacement Linkage" : "Parts: none";
    }
}
