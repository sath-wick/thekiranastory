using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class ItemData : ScriptableObject
{
    [SerializeField] private int itemId;
    [SerializeField] private string itemName;
    [SerializeField] private float itemPrice;

    [SerializeField]
    [Unique]
    private ItemTags[] tags;

    [SerializeField]
    [Unique]
    private WeatherTags[] weatherTags;

    public int ItemId => itemId;
    public string ItemName => itemName;
    public float ItemPrice => itemPrice;
    public ItemTags[] ITags => tags;
    public WeatherTags[] WTags => weatherTags;

}

