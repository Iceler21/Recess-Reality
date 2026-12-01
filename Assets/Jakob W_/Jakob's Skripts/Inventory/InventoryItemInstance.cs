using System.Data;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image), typeof(Button))]
public class InventoryItemInstance : MonoBehaviour
{
    public ItemData data;

    private Image _image;

    public void OnEnable()
    {
        _image = GetComponent<Image>();
        _image.sprite = data.sprite;
    }

    public void Use()
    {
        data.itemBehavior.Invoke();

        Inventory.Items.Remove(data);
        FindAnyObjectByType<Inventory>().EvaluateInventory();
    }
}
