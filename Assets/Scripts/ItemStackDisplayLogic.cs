using System.Collections.Generic;
using UnityEngine;

public class ItemStackDisplayLogic : MonoBehaviour
{
    [SerializeField] private Sprite itemSprite;
    [SerializeField] private float itemOffset;
    [SerializeField] private int sortingOrder;
    private int initialCount = 20;
    private float lastY;
    private int itemCount;
    private Stack<GameObject> itemStack;
    void Start()
    {
        itemStack = new Stack<GameObject>();
        for (int i = 0; i < initialCount; i++)
        {
            AddItemToStack();
        }
    }

    private void AddItemToStack()
    {
        GameObject item = new($"StackItem_{itemCount}");
        item.transform.SetParent(transform, false);
        item.transform.position = Vector3.zero;
        itemStack.Push(item);
        itemCount++;
        SpriteRenderer sr = item.AddComponent<SpriteRenderer>();
        sr.sortingOrder = sortingOrder;
        sr.sprite = itemSprite;
        item.transform.localPosition = new(0f, lastY + itemOffset, 0f);
        lastY = item.transform.localPosition.y;
        Debug.Log("Item Added");
    }

    private void RemoveItemFromStack()
    {
        itemCount--;
        Destroy(itemStack.Pop());

    }
}
