using UnityEngine;

public class Inventario : MonoBehaviour
{
    [Header("Story Items")]
    public bool hasBranch = false;
    public bool hasKey = false;
    public bool hasSpear = false;
    public bool hasSanityBook = false;
    public bool hasHealingFlask = false;

    public void CollectItem(string itemName)
    {
        switch (itemName)
        {
            case "Branch": hasBranch = true; break;
            case "Key": hasKey = true; break;
            case "Spear": hasSpear = true; break;
            case "Book": hasSanityBook = true; break;
            case "Flask": hasHealingFlask = true; break;
        }
        Debug.Log("Collected: " + itemName);
    }
}